using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;

namespace HimawariDownloader
{
    /// <summary>
    /// 瓦片下载和图片拼接
    /// </summary>
    public class TileDownloader
    {
        private const int TileSize = 550; // 每个瓦片 550x550

        /// <summary>
        /// 下载进度回调
        /// </summary>
        public event Action<int, int, string> OnProgress; // current, total, status

        /// <summary>
        /// 下载并拼接一个完整的图像
        /// </summary>
        public bool DownloadAndJoin(ImageGroup group, string outputDir, int jpegQuality = 90)
        {
            if (!group.IsComplete)
                return false;

            try
            {
                // 创建日期目录
                string dateDir = Path.Combine(outputDir, group.FormattedDate());
                Directory.CreateDirectory(dateDir);

                // 输出文件路径: HH_mm.jpg
                string outputFile = Path.Combine(dateDir, $"{group.FormattedTime()}.jpg");

                // 如果已存在，跳过
                if (File.Exists(outputFile))
                    return true;

                // 临时目录存放瓦片
                string tempDir = Path.Combine(dateDir, "temp");
                Directory.CreateDirectory(tempDir);

                // 1. 下载所有瓦片
                int total = group.Tiles.Count;
                int current = 0;

                foreach (var tile in group.Tiles)
                {
                    current++;
                    OnProgress?.Invoke(current, total, $"下载 {group.FormattedTime()} ({current}/{total})");

                    string tilePath = Path.Combine(tempDir, $"{tile.II}_{tile.JJ}.png");
                    if (!DownloadTile(tile.SecureUrl, tilePath))
                    {
                        // 下载失败，清理临时文件
                        CleanupTemp(tempDir);
                        return false;
                    }
                }

                // 2. 拼接瓦片
                OnProgress?.Invoke(0, 1, $"拼接 {group.FormattedTime()}...");
                JoinTiles(tempDir, outputFile, group.Size, jpegQuality);

                // 3. 清理临时文件
                CleanupTemp(tempDir);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool DownloadTile(string url, string outputPath)
        {
            try
            {
                var request = WebRequest.Create(url) as HttpWebRequest;
                request.Method = "GET";
                request.Timeout = 15000;
                request.ReadWriteTimeout = 30000;

                using (var response = request.GetResponse() as HttpWebResponse)
                {
                    if (response.StatusCode != HttpStatusCode.OK)
                        return false;

                    using (var stream = response.GetResponseStream())
                    using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        stream.CopyTo(fs);
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void JoinTiles(string tempDir, string outputFile, int size, int jpegQuality)
        {
            int totalSize = TileSize * size;
            using (var bitmap = new Bitmap(totalSize, totalSize))
            using (var g = Graphics.FromImage(bitmap))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                for (int ii = 0; ii < size; ii++)
                {
                    for (int jj = 0; jj < size; jj++)
                    {
                        string tilePath = Path.Combine(tempDir, $"{ii}_{jj}.png");
                        using (var tile = Image.FromFile(tilePath))
                        {
                            g.DrawImage(tile, TileSize * ii, TileSize * jj, TileSize, TileSize);
                        }
                    }
                }

                // 保存为 JPG
                var encoder = ImageCodecInfo.GetImageEncoders()
                    .First(c => c.FormatID == System.Drawing.Imaging.ImageFormat.Jpeg.Guid);
                var encoderParams = new EncoderParameters(1);
                encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, (long)jpegQuality);

                bitmap.Save(outputFile, encoder, encoderParams);
            }
        }

        private void CleanupTemp(string tempDir)
        {
            try
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, true);
            }
            catch { }
        }
    }
}
