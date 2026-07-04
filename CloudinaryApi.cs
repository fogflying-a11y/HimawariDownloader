using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace HimawariDownloader
{
    /// <summary>
    /// 从 public_id 解析出的瓦片信息
    /// </summary>
    public class TileInfo
    {
        public string PublicId { get; set; }  // Cloudinary public_id
        public string Date { get; set; }      // "2026/07/04"
        public string Time { get; set; }      // "145000"
        public int Size { get; set; }         // 4 (表示 4x4)
        public int II { get; set; }           // 行坐标
        public int JJ { get; set; }           // 列坐标
        public string SecureUrl { get; set; } // Cloudinary URL

        /// <summary>
        /// 时间戳，如 "2026/07/04/145000"
        /// </summary>
        public string Timestamp => $"{Date}/{Time}";

        /// <summary>
        /// 格式化时间，如 "14_50"
        /// </summary>
        public string FormattedTime => $"{Time.Substring(0, 2)}_{Time.Substring(2, 2)}";

        /// <summary>
        /// 格式化日期，如 "2026-07-04"
        /// </summary>
        public string FormattedDate => Date.Replace("/", "-");
    }

    /// <summary>
    /// 按时间戳分组的完整图像信息
    /// </summary>
    public class ImageGroup
    {
        public string Timestamp { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public int Size { get; set; }
        public List<TileInfo> Tiles { get; set; } = new List<TileInfo>();
        public bool IsComplete => Tiles.Count == Size * Size;

        /// <summary>
        /// 格式化时间，如 "14_50"
        /// </summary>
        public string FormattedTime() => $"{Time.Substring(0, 2)}_{Time.Substring(2, 2)}";

        /// <summary>
        /// 格式化日期，如 "2026-07-04"
        /// </summary>
        public string FormattedDate() => Date.Replace("/", "-");
    }

    /// <summary>
    /// Cloudinary Admin API 调用
    /// </summary>
    public static class CloudinaryApi
    {
        /// <summary>
        /// 获取所有已缓存的瓦片资源
        /// </summary>
        public static List<TileInfo> GetAllTiles(string cloudName, string apiKey, string apiSecret)
        {
            var tiles = new List<TileInfo>();
            string cursor = null;

            do
            {
                string url = $"https://api.cloudinary.com/v1_1/{cloudName}/resources/image?max_results=500";
                if (!string.IsNullOrEmpty(cursor))
                    url += $"&next_cursor={cursor}";

                string json = CallApi(url, apiKey, apiSecret);
                if (string.IsNullOrEmpty(json))
                    break;

                // 解析 resources 数组
                var newTiles = ParseResources(json);
                tiles.AddRange(newTiles);

                // 检查是否有下一页
                cursor = ParseNextCursor(json);
            } while (!string.IsNullOrEmpty(cursor));

            return tiles;
        }

        private static string CallApi(string url, string apiKey, string apiSecret)
        {
            try
            {
                var request = WebRequest.Create(url) as HttpWebRequest;
                request.Method = "GET";
                request.Timeout = 30000;

                string auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}"));
                request.Headers.Add("Authorization", $"Basic {auth}");

                using (var response = request.GetResponse() as HttpWebResponse)
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static List<TileInfo> ParseResources(string json)
        {
            var tiles = new List<TileInfo>();

            // 简单的 JSON 解析（避免引入外部依赖）
            // 查找所有 "public_id":"..." 和 "secure_url":"..."
            var publicIdPattern = new Regex(@"""public_id"":""([^""]+)""");
            var secureUrlPattern = new Regex(@"""secure_url"":""([^""]+)""");

            var publicIdMatches = publicIdPattern.Matches(json);
            var secureUrlMatches = secureUrlPattern.Matches(json);

            for (int i = 0; i < publicIdMatches.Count && i < secureUrlMatches.Count; i++)
            {
                string publicId = publicIdMatches[i].Groups[1].Value;
                string secureUrl = secureUrlMatches[i].Groups[1].Value;

                var tile = ParsePublicId(publicId, secureUrl);
                if (tile != null)
                    tiles.Add(tile);
            }

            return tiles;
        }

        /// <summary>
        /// 解析 public_id 提取瓦片信息
        /// public_id 格式: https://himawari.asia/img/D531106/4d/550/2026/07/04/145000_3_3.png
        /// </summary>
        private static TileInfo ParsePublicId(string publicId, string secureUrl)
        {
            // 正则匹配: /(\d)d/550/(\d{4})/(\d{2})/(\d{2})/(\d{6})_(\d+)_(\d+)\.png
            var pattern = new Regex(@"/(\d)d/550/(\d{4})/(\d{2})/(\d{2})/(\d{6})_(\d+)_(\d+)\.png");
            var match = pattern.Match(publicId);

            if (!match.Success)
                return null;

            int size = int.Parse(match.Groups[1].Value);
            string year = match.Groups[2].Value;
            string month = match.Groups[3].Value;
            string day = match.Groups[4].Value;
            string time = match.Groups[5].Value;
            int ii = int.Parse(match.Groups[6].Value);
            int jj = int.Parse(match.Groups[7].Value);

            return new TileInfo
            {
                PublicId = publicId,
                Date = $"{year}/{month}/{day}",
                Time = time,
                Size = size,
                II = ii,
                JJ = jj,
                SecureUrl = secureUrl
            };
        }

        private static string ParseNextCursor(string json)
        {
            var pattern = new Regex(@"""next_cursor"":""([^""]+)""");
            var match = pattern.Match(json);
            return match.Success ? match.Groups[1].Value : null;
        }

        /// <summary>
        /// 按时间戳分组
        /// </summary>
        public static Dictionary<string, ImageGroup> GroupByTimestamp(List<TileInfo> tiles)
        {
            var groups = new Dictionary<string, ImageGroup>();

            foreach (var tile in tiles)
            {
                if (!groups.ContainsKey(tile.Timestamp))
                {
                    groups[tile.Timestamp] = new ImageGroup
                    {
                        Timestamp = tile.Timestamp,
                        Date = tile.Date,
                        Time = tile.Time,
                        Size = tile.Size
                    };
                }
                groups[tile.Timestamp].Tiles.Add(tile);
            }

            return groups;
        }

        /// <summary>
        /// 按日期分组
        /// </summary>
        public static SortedDictionary<string, List<ImageGroup>> GroupByDate(Dictionary<string, ImageGroup> groups)
        {
            var byDate = new SortedDictionary<string, List<ImageGroup>>();

            foreach (var group in groups.Values)
            {
                string dateKey = group.FormattedDate();
                if (!byDate.ContainsKey(dateKey))
                    byDate[dateKey] = new List<ImageGroup>();
                byDate[dateKey].Add(group);
            }

            // 按时间排序每组
            foreach (var list in byDate.Values)
                list.Sort((a, b) => a.Time.CompareTo(b.Time));

            return byDate;
        }

        /// <summary>
        /// 删除 Cloudinary 上的资源
        /// </summary>
        /// <param name="cloudName">Cloud Name</param>
        /// <param name="apiKey">API Key</param>
        /// <param name="apiSecret">API Secret</param>
        /// <param name="publicIds">要删除的 public_id 列表</param>
        /// <returns>删除成功的数量</returns>
        public static int DeleteResources(string cloudName, string apiKey, string apiSecret, List<string> publicIds)
        {
            if (publicIds == null || publicIds.Count == 0)
                return 0;

            try
            {
                string url = $"https://api.cloudinary.com/v1_1/{cloudName}/resources/image";

                // 构建 body: public_ids[]=xxx&public_ids[]=yyy
                var bodyParts = new List<string>();
                foreach (var id in publicIds)
                    bodyParts.Add("public_ids[]=" + Uri.EscapeDataString(id));
                string body = string.Join("&", bodyParts);

                var request = WebRequest.Create(url) as HttpWebRequest;
                request.Method = "DELETE";
                request.Timeout = 60000;
                request.ContentType = "application/x-www-form-urlencoded";

                string auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}"));
                request.Headers.Add("Authorization", $"Basic {auth}");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(body);
                request.ContentLength = bodyBytes.Length;
                using (var stream = request.GetRequestStream())
                {
                    stream.Write(bodyBytes, 0, bodyBytes.Length);
                }

                using (var response = request.GetResponse() as HttpWebResponse)
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        string json = reader.ReadToEnd();
                        // 解析 "deleted" 对象中值为 "deleted" 的数量
                        var deletedPattern = new Regex(@"""deleted"":\{([^}]+)\}");
                        var match = deletedPattern.Match(json);
                        if (match.Success)
                        {
                            string deletedObj = match.Groups[1].Value;
                            int count = Regex.Matches(deletedObj, @"""deleted""").Count;
                            return count > 0 ? count : publicIds.Count;
                        }
                        return publicIds.Count;
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }

}
