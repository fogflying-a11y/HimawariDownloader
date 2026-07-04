using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HimawariDownloader
{
    public partial class MainForm : Form
    {
        private List<TileInfo> _allTiles;
        private SortedDictionary<string, List<ImageGroup>> _groupsByDate;
        private string _configPath;

        public MainForm()
        {
            InitializeComponent();
            txtOutputPath.Text = @"E:\Persion\images";
            var iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.ico");
            if (System.IO.File.Exists(iconPath))
                this.Icon = new System.Drawing.Icon(iconPath);

            _configPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.txt");
            LoadConfig();

            this.FormClosing += MainForm_FormClosing;
        }

        private void LoadConfig()
        {
            if (!File.Exists(_configPath))
                return;
            try
            {
                var lines = File.ReadAllLines(_configPath);
                var dict = new Dictionary<string, string>();
                foreach (var line in lines)
                {
                    var idx = line.IndexOf('=');
                    if (idx > 0)
                        dict[line.Substring(0, idx).Trim()] = line.Substring(idx + 1).Trim();
                }
                if (dict.ContainsKey("CloudName")) txtCloudName.Text = dict["CloudName"];
                if (dict.ContainsKey("ApiKey")) txtApiKey.Text = dict["ApiKey"];
                if (dict.ContainsKey("ApiSecret")) txtApiSecret.Text = dict["ApiSecret"];
                if (dict.ContainsKey("OutputPath")) txtOutputPath.Text = dict["OutputPath"];
            }
            catch { }
        }

        private void SaveConfig()
        {
            try
            {
                File.WriteAllLines(_configPath, new string[]
                {
                    $"CloudName={txtCloudName.Text.Trim()}",
                    $"ApiKey={txtApiKey.Text.Trim()}",
                    $"ApiSecret={txtApiSecret.Text.Trim()}",
                    $"OutputPath={txtOutputPath.Text.Trim()}"
                });
            }
            catch { }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveConfig();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            string cloudName = txtCloudName.Text.Trim();
            string apiKey = txtApiKey.Text.Trim();
            string apiSecret = txtApiSecret.Text.Trim();

            if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
            {
                MessageBox.Show("请填写完整的 Cloudinary 配置信息", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLoad.Enabled = false;
            lblStatus.Text = "正在加载资源列表...";
            pgbProgress.Style = ProgressBarStyle.Marquee;

            try
            {
                _allTiles = await Task.Run(() => CloudinaryApi.GetAllTiles(cloudName, apiKey, apiSecret));

                if (_allTiles == null || _allTiles.Count == 0)
                {
                    lblStatus.Text = "未找到任何缓存资源";
                    MessageBox.Show("未找到任何缓存资源，请检查配置或确认 Cloudinary 上已有缓存数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var groups = CloudinaryApi.GroupByTimestamp(_allTiles);
                _groupsByDate = CloudinaryApi.GroupByDate(groups);

                // 显示日期列表
                lstDates.Items.Clear();
                foreach (var date in _groupsByDate.Keys)
                {
                    var list = _groupsByDate[date];
                    int completeCount = 0;
                    foreach (var g in list)
                        if (g.IsComplete) completeCount++;
                    lstDates.Items.Add($"{date}  ({completeCount}/{list.Count} 完整)");
                }

                lblStatus.Text = $"加载完成，共 {_allTiles.Count} 个瓦片，{_groupsByDate.Count} 天";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "加载失败";
                MessageBox.Show($"加载失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLoad.Enabled = true;
                pgbProgress.Style = ProgressBarStyle.Blocks;
            }
        }

        private void lstDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDates.SelectedIndex < 0 || _groupsByDate == null)
                return;

            string selectedDate = new List<string>(_groupsByDate.Keys)[lstDates.SelectedIndex];
            var groups = _groupsByDate[selectedDate];

            clbTimes.Items.Clear();
            foreach (var group in groups)
            {
                string status = group.IsComplete ? "完整" : $"不完整 ({group.Tiles.Count}/{group.Size * group.Size})";
                string display = $"{group.FormattedTime()}  {status}";
                clbTimes.Items.Add(new TimeItem(group, display), group.IsComplete);
            }

            lblDateInfo.Text = $"共 {groups.Count} 组";
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbTimes.Items.Count; i++)
                clbTimes.SetItemChecked(i, true);
        }

        private void btnSelectNone_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbTimes.Items.Count; i++)
                clbTimes.SetItemChecked(i, false);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_groupsByDate == null || lstDates.SelectedIndex < 0)
            {
                MessageBox.Show("请先加载资源列表并选择日期", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 收集选中的时间组中的所有瓦片 PublicId
            var publicIds = new List<string>();
            for (int i = 0; i < clbTimes.Items.Count; i++)
            {
                if (clbTimes.GetItemChecked(i))
                {
                    var item = clbTimes.Items[i] as TimeItem;
                    if (item != null)
                    {
                        foreach (var tile in item.Group.Tiles)
                            publicIds.Add(tile.PublicId);
                    }
                }
            }

            if (publicIds.Count == 0)
            {
                MessageBox.Show("请勾选要删除的时间戳", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 确认对话框
            string selectedDate = new List<string>(_groupsByDate.Keys)[lstDates.SelectedIndex];
            int checkedGroups = 0;
            for (int i = 0; i < clbTimes.Items.Count; i++)
                if (clbTimes.GetItemChecked(i)) checkedGroups++;

            var result = MessageBox.Show(
                $"确定要从 Cloudinary 删除以下资源吗？\n\n" +
                $"日期: {selectedDate}\n" +
                $"时间组: {checkedGroups} 组\n" +
                $"瓦片数: {publicIds.Count} 个\n\n" +
                $"此操作不可撤销！",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            btnDelete.Enabled = false;
            btnLoad.Enabled = false;
            lblStatus.Text = "正在删除...";
            pgbProgress.Style = ProgressBarStyle.Marquee;

            try
            {
                string cloudName = txtCloudName.Text.Trim();
                string apiKey = txtApiKey.Text.Trim();
                string apiSecret = txtApiSecret.Text.Trim();

                int deleted = await Task.Run(() => CloudinaryApi.DeleteResources(cloudName, apiKey, apiSecret, publicIds));

                lblStatus.Text = $"删除完成，成功删除 {deleted}/{publicIds.Count} 个资源";
                MessageBox.Show($"删除完成！\n成功: {deleted}\n总计: {publicIds.Count}", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 重新加载列表
                await Task.Run(() => { }); // 确保 UI 更新
                btnLoad_Click(sender, e);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "删除失败";
                MessageBox.Show($"删除失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
                btnLoad.Enabled = true;
                pgbProgress.Style = ProgressBarStyle.Blocks;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择输出目录";
                if (dialog.ShowDialog() == DialogResult.OK)
                    txtOutputPath.Text = dialog.SelectedPath;
            }
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            string outputPath = txtOutputPath.Text.Trim();
            if (string.IsNullOrEmpty(outputPath))
            {
                MessageBox.Show("请指定输出路径", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedGroups = new List<ImageGroup>();
            for (int i = 0; i < clbTimes.Items.Count; i++)
            {
                if (clbTimes.GetItemChecked(i))
                {
                    var item = clbTimes.Items[i] as TimeItem;
                    if (item != null && item.Group.IsComplete)
                        selectedGroups.Add(item.Group);
                }
            }

            if (selectedGroups.Count == 0)
            {
                MessageBox.Show("请选择至少一个完整的时间戳", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quality = (int)nudQuality.Value;
            var downloader = new TileDownloader();
            downloader.OnProgress += (current, total, status) =>
            {
                if (InvokeRequired)
                    Invoke(new Action(() => UpdateProgress(current, total, status)));
                else
                    UpdateProgress(current, total, status);
            };

            btnDownload.Enabled = false;
            btnLoad.Enabled = false;

            int successCount = 0;
            int totalGroups = selectedGroups.Count;

            for (int i = 0; i < selectedGroups.Count; i++)
            {
                var group = selectedGroups[i];
                lblStatus.Text = $"处理 {i + 1}/{totalGroups}: {group.FormattedTime()}";
                pgbProgress.Value = (i * 100) / totalGroups;

                bool success = await Task.Run(() => downloader.DownloadAndJoin(group, outputPath, quality));
                if (success)
                    successCount++;
            }

            pgbProgress.Value = 100;
            lblStatus.Text = $"完成！成功 {successCount}/{totalGroups}";
            MessageBox.Show($"下载完成！\n成功: {successCount}\n失败: {totalGroups - successCount}", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDownload.Enabled = true;
            btnLoad.Enabled = true;
        }

        private void UpdateProgress(int current, int total, string status)
        {
            if (total > 0)
                pgbProgress.Value = (current * 100) / total;
            lblStatus.Text = status;
        }
    }

    internal class TimeItem
    {
        public ImageGroup Group { get; }
        private string _display;

        public TimeItem(ImageGroup group, string display)
        {
            Group = group;
            _display = display;
        }

        public override string ToString() => _display;
    }
}
