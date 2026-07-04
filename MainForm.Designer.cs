namespace HimawariDownloader
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpConfig = new System.Windows.Forms.GroupBox();
            this.lblCloudName = new System.Windows.Forms.Label();
            this.txtCloudName = new System.Windows.Forms.TextBox();
            this.lblApiKey = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.lblApiSecret = new System.Windows.Forms.Label();
            this.txtApiSecret = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.grpDates = new System.Windows.Forms.GroupBox();
            this.lstDates = new System.Windows.Forms.ListBox();
            this.lblDateInfo = new System.Windows.Forms.Label();
            this.grpTimes = new System.Windows.Forms.GroupBox();
            this.clbTimes = new System.Windows.Forms.CheckedListBox();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnSelectNone = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpOutput = new System.Windows.Forms.GroupBox();
            this.lblOutputPath = new System.Windows.Forms.Label();
            this.txtOutputPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblQuality = new System.Windows.Forms.Label();
            this.nudQuality = new System.Windows.Forms.NumericUpDown();
            this.btnDownload = new System.Windows.Forms.Button();
            this.grpProgress = new System.Windows.Forms.GroupBox();
            this.pgbProgress = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpConfig.SuspendLayout();
            this.grpDates.SuspendLayout();
            this.grpTimes.SuspendLayout();
            this.grpOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuality)).BeginInit();
            this.grpProgress.SuspendLayout();
            this.SuspendLayout();
            //
            // grpConfig
            //
            this.grpConfig.Controls.Add(this.lblCloudName);
            this.grpConfig.Controls.Add(this.txtCloudName);
            this.grpConfig.Controls.Add(this.lblApiKey);
            this.grpConfig.Controls.Add(this.txtApiKey);
            this.grpConfig.Controls.Add(this.lblApiSecret);
            this.grpConfig.Controls.Add(this.txtApiSecret);
            this.grpConfig.Controls.Add(this.btnLoad);
            this.grpConfig.Location = new System.Drawing.Point(12, 12);
            this.grpConfig.Name = "grpConfig";
            this.grpConfig.Size = new System.Drawing.Size(660, 100);
            this.grpConfig.TabIndex = 0;
            this.grpConfig.TabStop = false;
            this.grpConfig.Text = "Cloudinary 配置";
            //
            // lblCloudName
            //
            this.lblCloudName.AutoSize = true;
            this.lblCloudName.Location = new System.Drawing.Point(10, 25);
            this.lblCloudName.Name = "lblCloudName";
            this.lblCloudName.Size = new System.Drawing.Size(70, 13);
            this.lblCloudName.TabIndex = 0;
            this.lblCloudName.Text = "Cloud Name:";
            //
            // txtCloudName
            //
            this.txtCloudName.Location = new System.Drawing.Point(90, 22);
            this.txtCloudName.Name = "txtCloudName";
            this.txtCloudName.Size = new System.Drawing.Size(150, 20);
            this.txtCloudName.TabIndex = 1;
            //
            // lblApiKey
            //
            this.lblApiKey.AutoSize = true;
            this.lblApiKey.Location = new System.Drawing.Point(250, 25);
            this.lblApiKey.Name = "lblApiKey";
            this.lblApiKey.Size = new System.Drawing.Size(50, 13);
            this.lblApiKey.TabIndex = 2;
            this.lblApiKey.Text = "API Key:";
            //
            // txtApiKey
            //
            this.txtApiKey.Location = new System.Drawing.Point(310, 22);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.Size = new System.Drawing.Size(150, 20);
            this.txtApiKey.TabIndex = 3;
            //
            // lblApiSecret
            //
            this.lblApiSecret.AutoSize = true;
            this.lblApiSecret.Location = new System.Drawing.Point(10, 55);
            this.lblApiSecret.Name = "lblApiSecret";
            this.lblApiSecret.Size = new System.Drawing.Size(65, 13);
            this.lblApiSecret.TabIndex = 4;
            this.lblApiSecret.Text = "API Secret:";
            //
            // txtApiSecret
            //
            this.txtApiSecret.Location = new System.Drawing.Point(90, 52);
            this.txtApiSecret.Name = "txtApiSecret";
            this.txtApiSecret.PasswordChar = '*';
            this.txtApiSecret.Size = new System.Drawing.Size(150, 20);
            this.txtApiSecret.TabIndex = 5;
            //
            // btnLoad
            //
            this.btnLoad.Location = new System.Drawing.Point(310, 50);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(150, 25);
            this.btnLoad.TabIndex = 6;
            this.btnLoad.Text = "加载资源列表";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            //
            // grpDates
            //
            this.grpDates.Controls.Add(this.lstDates);
            this.grpDates.Controls.Add(this.lblDateInfo);
            this.grpDates.Location = new System.Drawing.Point(12, 120);
            this.grpDates.Name = "grpDates";
            this.grpDates.Size = new System.Drawing.Size(200, 320);
            this.grpDates.TabIndex = 1;
            this.grpDates.TabStop = false;
            this.grpDates.Text = "日期列表";
            //
            // lstDates
            //
            this.lstDates.FormattingEnabled = true;
            this.lstDates.Location = new System.Drawing.Point(10, 20);
            this.lstDates.Name = "lstDates";
            this.lstDates.Size = new System.Drawing.Size(180, 264);
            this.lstDates.TabIndex = 0;
            this.lstDates.SelectedIndexChanged += new System.EventHandler(this.lstDates_SelectedIndexChanged);
            //
            // lblDateInfo
            //
            this.lblDateInfo.AutoSize = true;
            this.lblDateInfo.Location = new System.Drawing.Point(10, 290);
            this.lblDateInfo.Name = "lblDateInfo";
            this.lblDateInfo.Size = new System.Drawing.Size(0, 13);
            this.lblDateInfo.TabIndex = 1;
            //
            // grpTimes
            //
            this.grpTimes.Controls.Add(this.clbTimes);
            this.grpTimes.Controls.Add(this.btnSelectAll);
            this.grpTimes.Controls.Add(this.btnSelectNone);
            this.grpTimes.Controls.Add(this.btnDelete);
            this.grpTimes.Location = new System.Drawing.Point(220, 120);
            this.grpTimes.Name = "grpTimes";
            this.grpTimes.Size = new System.Drawing.Size(450, 320);
            this.grpTimes.TabIndex = 2;
            this.grpTimes.TabStop = false;
            this.grpTimes.Text = "时间戳列表";
            //
            // clbTimes
            //
            this.clbTimes.CheckOnClick = true;
            this.clbTimes.FormattingEnabled = true;
            this.clbTimes.Location = new System.Drawing.Point(10, 20);
            this.clbTimes.Name = "clbTimes";
            this.clbTimes.Size = new System.Drawing.Size(430, 244);
            this.clbTimes.TabIndex = 0;
            //
            // btnSelectAll
            //
            this.btnSelectAll.Location = new System.Drawing.Point(10, 275);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(80, 25);
            this.btnSelectAll.TabIndex = 1;
            this.btnSelectAll.Text = "全选";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            //
            // btnSelectNone
            //
            this.btnSelectNone.Location = new System.Drawing.Point(100, 275);
            this.btnSelectNone.Name = "btnSelectNone";
            this.btnSelectNone.Size = new System.Drawing.Size(80, 25);
            this.btnSelectNone.TabIndex = 2;
            this.btnSelectNone.Text = "取消全选";
            this.btnSelectNone.UseVisualStyleBackColor = true;
            this.btnSelectNone.Click += new System.EventHandler(this.btnSelectNone_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(190, 275);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 25);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "删除选中";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // grpOutput
            //
            this.grpOutput.Controls.Add(this.lblOutputPath);
            this.grpOutput.Controls.Add(this.txtOutputPath);
            this.grpOutput.Controls.Add(this.btnBrowse);
            this.grpOutput.Controls.Add(this.lblQuality);
            this.grpOutput.Controls.Add(this.nudQuality);
            this.grpOutput.Controls.Add(this.btnDownload);
            this.grpOutput.Location = new System.Drawing.Point(12, 450);
            this.grpOutput.Name = "grpOutput";
            this.grpOutput.Size = new System.Drawing.Size(660, 80);
            this.grpOutput.TabIndex = 3;
            this.grpOutput.TabStop = false;
            this.grpOutput.Text = "输出设置";
            //
            // lblOutputPath
            //
            this.lblOutputPath.AutoSize = true;
            this.lblOutputPath.Location = new System.Drawing.Point(10, 25);
            this.lblOutputPath.Name = "lblOutputPath";
            this.lblOutputPath.Size = new System.Drawing.Size(55, 13);
            this.lblOutputPath.TabIndex = 0;
            this.lblOutputPath.Text = "输出路径:";
            //
            // txtOutputPath
            //
            this.txtOutputPath.Location = new System.Drawing.Point(75, 22);
            this.txtOutputPath.Name = "txtOutputPath";
            this.txtOutputPath.Size = new System.Drawing.Size(380, 20);
            this.txtOutputPath.TabIndex = 1;
            //
            // btnBrowse
            //
            this.btnBrowse.Location = new System.Drawing.Point(465, 20);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(60, 25);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            //
            // lblQuality
            //
            this.lblQuality.AutoSize = true;
            this.lblQuality.Location = new System.Drawing.Point(540, 25);
            this.lblQuality.Name = "lblQuality";
            this.lblQuality.Size = new System.Drawing.Size(35, 13);
            this.lblQuality.TabIndex = 3;
            this.lblQuality.Text = "质量:";
            //
            // nudQuality
            //
            this.nudQuality.Location = new System.Drawing.Point(580, 22);
            this.nudQuality.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudQuality.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudQuality.Name = "nudQuality";
            this.nudQuality.Size = new System.Drawing.Size(60, 20);
            this.nudQuality.TabIndex = 4;
            this.nudQuality.Value = new decimal(new int[] { 90, 0, 0, 0 });
            //
            // btnDownload
            //
            this.btnDownload.Location = new System.Drawing.Point(10, 50);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(630, 25);
            this.btnDownload.TabIndex = 5;
            this.btnDownload.Text = "下载并拼接选中项";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            //
            // grpProgress
            //
            this.grpProgress.Controls.Add(this.pgbProgress);
            this.grpProgress.Controls.Add(this.lblStatus);
            this.grpProgress.Location = new System.Drawing.Point(12, 540);
            this.grpProgress.Name = "grpProgress";
            this.grpProgress.Size = new System.Drawing.Size(660, 60);
            this.grpProgress.TabIndex = 4;
            this.grpProgress.TabStop = false;
            this.grpProgress.Text = "进度";
            //
            // pgbProgress
            //
            this.pgbProgress.Location = new System.Drawing.Point(10, 20);
            this.pgbProgress.Name = "pgbProgress";
            this.pgbProgress.Size = new System.Drawing.Size(630, 20);
            this.pgbProgress.TabIndex = 0;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 42);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 1;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 611);
            this.Controls.Add(this.grpProgress);
            this.Controls.Add(this.grpOutput);
            this.Controls.Add(this.grpTimes);
            this.Controls.Add(this.grpDates);
            this.Controls.Add(this.grpConfig);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Himawari Cache Downloader";
            this.grpConfig.ResumeLayout(false);
            this.grpConfig.PerformLayout();
            this.grpDates.ResumeLayout(false);
            this.grpDates.PerformLayout();
            this.grpTimes.ResumeLayout(false);
            this.grpOutput.ResumeLayout(false);
            this.grpOutput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuality)).EndInit();
            this.grpProgress.ResumeLayout(false);
            this.grpProgress.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpConfig;
        private System.Windows.Forms.Label lblCloudName;
        private System.Windows.Forms.TextBox txtCloudName;
        private System.Windows.Forms.Label lblApiKey;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Label lblApiSecret;
        private System.Windows.Forms.TextBox txtApiSecret;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.GroupBox grpDates;
        private System.Windows.Forms.ListBox lstDates;
        private System.Windows.Forms.Label lblDateInfo;
        private System.Windows.Forms.GroupBox grpTimes;
        private System.Windows.Forms.CheckedListBox clbTimes;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnSelectNone;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpOutput;
        private System.Windows.Forms.Label lblOutputPath;
        private System.Windows.Forms.TextBox txtOutputPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.NumericUpDown nudQuality;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.GroupBox grpProgress;
        private System.Windows.Forms.ProgressBar pgbProgress;
        private System.Windows.Forms.Label lblStatus;
    }
}
