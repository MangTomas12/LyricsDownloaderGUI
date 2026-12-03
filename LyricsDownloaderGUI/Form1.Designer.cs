using Font = System.Drawing.Font;

namespace LyricsDownloaderGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            sidebarPanel = new Panel();
            btnNavDashboard = new Button();
            btnNavDownloads = new Button();
            btnNavSearch = new Button();
            btnNavSettings = new Button();
            contentPanel = new Panel();
            panelDashboard = new Panel();
            panelDownloads = new Panel();
            panelSearch = new Panel();
            panelSettings = new Panel();

            lblTitle = new Label();
            button1 = new Button();
            divider = new Panel();

            lblSpotifyCredentials = new Label();
            lblClientId = new Label();
            txtClientId = new TextBox();
            lblClientSecret = new Label();
            txtClientSecret = new TextBox();
            lblUrl = new Label();
            txtSpotifyUrl = new TextBox();
            lblSearchTrack = new Label();
            txtSearchTrack = new TextBox();
            btnSearch = new Button();
            lstSearchResults = new ListBox();
            lblFolder = new Label();
            txtOutputFolder = new TextBox();
            btnBrowseFolder = new Button();
            lblScript = new Label();
            txtScriptPath = new TextBox();
            btnBrowseScript = new Button();
            chkWatch = new CheckBox();
            btnDownload = new Button();
            btnFetchLyrics = new Button();
            btnStop = new Button();
            chkDebugMode = new CheckBox();
            progressBar1 = new ProgressBar();
            logBox = new TextBox();

            SuspendLayout();

            // sidebarPanel
            sidebarPanel.BackColor = Color.FromArgb(18, 18, 20);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(180, 720);
            sidebarPanel.TabIndex = 0;

            // btnNavDashboard
            btnNavDashboard.BackColor = Color.FromArgb(52, 52, 58);
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavDashboard.ForeColor = Color.FromArgb(245, 245, 245);
            btnNavDashboard.Location = new Point(16, 24);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Size = new Size(148, 42);
            btnNavDashboard.TabIndex = 0;
            btnNavDashboard.Text = "Dashboard";
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += BtnNavDashboard_Click;

            btnNavDownloads.BackColor = Color.FromArgb(25, 25, 28);
            btnNavDownloads.FlatAppearance.BorderSize = 0;
            btnNavDownloads.FlatStyle = FlatStyle.Flat;
            btnNavDownloads.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavDownloads.ForeColor = Color.FromArgb(210, 210, 210);
            btnNavDownloads.Location = new Point(16, 80);
            btnNavDownloads.Name = "btnNavDownloads";
            btnNavDownloads.Size = new Size(148, 42);
            btnNavDownloads.TabIndex = 1;
            btnNavDownloads.Text = "Downloads";
            btnNavDownloads.UseVisualStyleBackColor = false;
            btnNavDownloads.Click += BtnNavDownloads_Click;

            btnNavSearch.BackColor = Color.FromArgb(25, 25, 28);
            btnNavSearch.FlatAppearance.BorderSize = 0;
            btnNavSearch.FlatStyle = FlatStyle.Flat;
            btnNavSearch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavSearch.ForeColor = Color.FromArgb(210, 210, 210);
            btnNavSearch.Location = new Point(16, 136);
            btnNavSearch.Name = "btnNavSearch";
            btnNavSearch.Size = new Size(148, 42);
            btnNavSearch.TabIndex = 2;
            btnNavSearch.Text = "Search";
            btnNavSearch.UseVisualStyleBackColor = false;
            btnNavSearch.Click += BtnNavSearch_Click;

            btnNavSettings.BackColor = Color.FromArgb(25, 25, 28);
            btnNavSettings.FlatAppearance.BorderSize = 0;
            btnNavSettings.FlatStyle = FlatStyle.Flat;
            btnNavSettings.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavSettings.ForeColor = Color.FromArgb(210, 210, 210);
            btnNavSettings.Location = new Point(16, 192);
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Size = new Size(148, 42);
            btnNavSettings.TabIndex = 3;
            btnNavSettings.Text = "Settings";
            btnNavSettings.UseVisualStyleBackColor = false;
            btnNavSettings.Click += BtnNavSettings_Click;

            sidebarPanel.Controls.Add(btnNavDashboard);
            sidebarPanel.Controls.Add(btnNavDownloads);
            sidebarPanel.Controls.Add(btnNavSearch);
            sidebarPanel.Controls.Add(btnNavSettings);

            // content panel
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(180, 0);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(920, 720);
            contentPanel.TabIndex = 1;

            // dashboard panel
            panelDashboard.BackColor = Color.FromArgb(30, 30, 30);
            panelDashboard.Location = new Point(0, 0);
            panelDashboard.Name = "panelDashboard";
            panelDashboard.Size = new Size(920, 720);
            panelDashboard.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(240, 240, 240);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(201, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Spotify Downloader";
            lblTitle.Click += lblTitle_Click;

            divider.BackColor = Color.FromArgb(62, 62, 66);
            divider.Location = new Point(20, 52);
            divider.Name = "divider";
            divider.Size = new Size(860, 1);
            divider.TabIndex = 1;

            button1.BackColor = Color.FromArgb(29, 185, 84);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 80);
            button1.Name = "button1";
            button1.Size = new Size(220, 54);
            button1.TabIndex = 15;
            button1.Text = "Open Lyricsify";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;

            // downloads panel
            panelDownloads.BackColor = Color.FromArgb(30, 30, 30);
            panelDownloads.Location = new Point(0, 0);
            panelDownloads.Name = "panelDownloads";
            panelDownloads.Size = new Size(920, 720);
            panelDownloads.TabIndex = 1;
            panelDownloads.Visible = false;

            lblUrl.AutoSize = true;
            lblUrl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUrl.ForeColor = Color.FromArgb(190, 190, 190);
            lblUrl.Location = new Point(20, 20);
            lblUrl.Name = "lblUrl";
            lblUrl.Size = new Size(192, 19);
            lblUrl.TabIndex = 2;
            lblUrl.Text = "Spotify link (track or playlist)";

            txtSpotifyUrl.BackColor = Color.FromArgb(45, 45, 48);
            txtSpotifyUrl.BorderStyle = BorderStyle.FixedSingle;
            txtSpotifyUrl.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSpotifyUrl.ForeColor = Color.FromArgb(240, 240, 240);
            txtSpotifyUrl.Location = new Point(20, 46);
            txtSpotifyUrl.Name = "txtSpotifyUrl";
            txtSpotifyUrl.Size = new Size(720, 25);
            txtSpotifyUrl.TabIndex = 3;

            lblFolder.AutoSize = true;
            lblFolder.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFolder.ForeColor = Color.FromArgb(190, 190, 190);
            lblFolder.Location = new Point(20, 88);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new Size(146, 19);
            lblFolder.TabIndex = 4;
            lblFolder.Text = "Output / music folder";

            txtOutputFolder.BackColor = Color.FromArgb(45, 45, 48);
            txtOutputFolder.BorderStyle = BorderStyle.FixedSingle;
            txtOutputFolder.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOutputFolder.ForeColor = Color.FromArgb(240, 240, 240);
            txtOutputFolder.Location = new Point(20, 114);
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.Size = new Size(620, 25);
            txtOutputFolder.TabIndex = 5;

            btnBrowseFolder.BackColor = Color.FromArgb(63, 63, 70);
            btnBrowseFolder.FlatAppearance.BorderSize = 0;
            btnBrowseFolder.FlatStyle = FlatStyle.Flat;
            btnBrowseFolder.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowseFolder.ForeColor = Color.FromArgb(230, 230, 230);
            btnBrowseFolder.Location = new Point(660, 113);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Size = new Size(100, 27);
            btnBrowseFolder.TabIndex = 6;
            btnBrowseFolder.Text = "Browse";
            btnBrowseFolder.UseVisualStyleBackColor = false;
            btnBrowseFolder.Click += BtnBrowseFolder_Click;

            lblScript.AutoSize = true;
            lblScript.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblScript.ForeColor = Color.FromArgb(190, 190, 190);
            lblScript.Location = new Point(20, 158);
            lblScript.Name = "lblScript";
            lblScript.Size = new Size(191, 19);
            lblScript.TabIndex = 7;
            lblScript.Text = "Path to index.js (lyrics script)";

            txtScriptPath.BackColor = Color.FromArgb(45, 45, 48);
            txtScriptPath.BorderStyle = BorderStyle.FixedSingle;
            txtScriptPath.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtScriptPath.ForeColor = Color.FromArgb(240, 240, 240);
            txtScriptPath.Location = new Point(20, 184);
            txtScriptPath.Name = "txtScriptPath";
            txtScriptPath.Size = new Size(620, 25);
            txtScriptPath.TabIndex = 8;

            btnBrowseScript.BackColor = Color.FromArgb(63, 63, 70);
            btnBrowseScript.FlatAppearance.BorderSize = 0;
            btnBrowseScript.FlatStyle = FlatStyle.Flat;
            btnBrowseScript.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowseScript.ForeColor = Color.FromArgb(230, 230, 230);
            btnBrowseScript.Location = new Point(660, 183);
            btnBrowseScript.Name = "btnBrowseScript";
            btnBrowseScript.Size = new Size(100, 27);
            btnBrowseScript.TabIndex = 9;
            btnBrowseScript.Text = "Browse";
            btnBrowseScript.UseVisualStyleBackColor = false;
            btnBrowseScript.Click += BtnBrowseScript_Click;

            chkWatch.AutoSize = true;
            chkWatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkWatch.ForeColor = Color.FromArgb(190, 190, 190);
            chkWatch.Location = new Point(20, 225);
            chkWatch.Name = "chkWatch";
            chkWatch.Size = new Size(237, 21);
            chkWatch.TabIndex = 10;
            chkWatch.Text = "Watch mode (auto-fetch new songs)";
            chkWatch.UseVisualStyleBackColor = false;

            btnDownload.BackColor = Color.FromArgb(29, 185, 84);
            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDownload.ForeColor = Color.White;
            btnDownload.Location = new Point(20, 270);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(160, 60);
            btnDownload.TabIndex = 11;
            btnDownload.Text = "Download";
            btnDownload.UseVisualStyleBackColor = false;
            btnDownload.Click += BtnDownload_Click;

            btnFetchLyrics.BackColor = Color.FromArgb(124, 77, 255);
            btnFetchLyrics.FlatAppearance.BorderSize = 0;
            btnFetchLyrics.FlatStyle = FlatStyle.Flat;
            btnFetchLyrics.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFetchLyrics.ForeColor = Color.White;
            btnFetchLyrics.Location = new Point(200, 270);
            btnFetchLyrics.Name = "btnFetchLyrics";
            btnFetchLyrics.Size = new Size(160, 60);
            btnFetchLyrics.TabIndex = 12;
            btnFetchLyrics.Text = "Fetch Lyrics";
            btnFetchLyrics.UseVisualStyleBackColor = false;
            btnFetchLyrics.Click += BtnFetchLyrics_Click;

            btnStop.BackColor = Color.FromArgb(60, 60, 60);
            btnStop.Enabled = false;
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStop.ForeColor = Color.FromArgb(220, 220, 220);
            btnStop.Location = new Point(380, 270);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(160, 60);
            btnStop.TabIndex = 13;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += BtnStop_Click;

            progressBar1.Location = new Point(20, 350);
            progressBar1.MarqueeAnimationSpeed = 30;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(740, 28);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 16;
            progressBar1.Visible = false;

            // search panel
            panelSearch.BackColor = Color.FromArgb(30, 30, 30);
            panelSearch.Location = new Point(0, 0);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(920, 720);
            panelSearch.TabIndex = 2;
            panelSearch.Visible = false;

            lblSpotifyCredentials.AutoSize = true;
            lblSpotifyCredentials.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSpotifyCredentials.ForeColor = Color.FromArgb(190, 190, 190);
            lblSpotifyCredentials.Location = new Point(20, 20);
            lblSpotifyCredentials.Name = "lblSpotifyCredentials";
            lblSpotifyCredentials.Size = new Size(277, 19);
            lblSpotifyCredentials.TabIndex = 97;
            lblSpotifyCredentials.Text = "Spotify API Credentials (for search feature)";

            lblClientId.AutoSize = true;
            lblClientId.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientId.ForeColor = Color.FromArgb(190, 190, 190);
            lblClientId.Location = new Point(20, 52);
            lblClientId.Name = "lblClientId";
            lblClientId.Size = new Size(52, 15);
            lblClientId.TabIndex = 98;
            lblClientId.Text = "Client ID";

            txtClientId.BackColor = Color.FromArgb(45, 45, 48);
            txtClientId.BorderStyle = BorderStyle.FixedSingle;
            txtClientId.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientId.ForeColor = Color.FromArgb(240, 240, 240);
            txtClientId.Location = new Point(20, 72);
            txtClientId.Name = "txtClientId";
            txtClientId.PlaceholderText = "Paste your Spotify Client ID";
            txtClientId.Size = new Size(320, 24);
            txtClientId.TabIndex = 103;

            lblClientSecret.AutoSize = true;
            lblClientSecret.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientSecret.ForeColor = Color.FromArgb(190, 190, 190);
            lblClientSecret.Location = new Point(360, 52);
            lblClientSecret.Name = "lblClientSecret";
            lblClientSecret.Size = new Size(73, 15);
            lblClientSecret.TabIndex = 99;
            lblClientSecret.Text = "Client Secret";

            txtClientSecret.BackColor = Color.FromArgb(45, 45, 48);
            txtClientSecret.BorderStyle = BorderStyle.FixedSingle;
            txtClientSecret.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientSecret.ForeColor = Color.FromArgb(240, 240, 240);
            txtClientSecret.Location = new Point(360, 72);
            txtClientSecret.Name = "txtClientSecret";
            txtClientSecret.PlaceholderText = "Paste your Spotify Client Secret";
            txtClientSecret.Size = new Size(320, 24);
            txtClientSecret.TabIndex = 104;
            txtClientSecret.UseSystemPasswordChar = true;

            lblSearchTrack.AutoSize = true;
            lblSearchTrack.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchTrack.ForeColor = Color.FromArgb(190, 190, 190);
            lblSearchTrack.Location = new Point(20, 112);
            lblSearchTrack.Name = "lblSearchTrack";
            lblSearchTrack.Size = new Size(137, 19);
            lblSearchTrack.TabIndex = 99;
            lblSearchTrack.Text = "Or search for a track";

            txtSearchTrack.BackColor = Color.FromArgb(45, 45, 48);
            txtSearchTrack.BorderStyle = BorderStyle.FixedSingle;
            txtSearchTrack.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchTrack.ForeColor = Color.FromArgb(240, 240, 240);
            txtSearchTrack.Location = new Point(20, 138);
            txtSearchTrack.Name = "txtSearchTrack";
            txtSearchTrack.PlaceholderText = "Song name or artist...";
            txtSearchTrack.Size = new Size(610, 25);
            txtSearchTrack.TabIndex = 100;

            btnSearch.BackColor = Color.FromArgb(63, 63, 70);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.FromArgb(230, 230, 230);
            btnSearch.Location = new Point(650, 138);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 27);
            btnSearch.TabIndex = 101;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;

            lstSearchResults.BackColor = Color.FromArgb(45, 45, 48);
            lstSearchResults.BorderStyle = BorderStyle.FixedSingle;
            lstSearchResults.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstSearchResults.ForeColor = Color.FromArgb(240, 240, 240);
            lstSearchResults.Location = new Point(20, 180);
            lstSearchResults.Name = "lstSearchResults";
            lstSearchResults.Size = new Size(730, 150);
            lstSearchResults.TabIndex = 102;
            lstSearchResults.DoubleClick += LstSearchResults_DoubleClick;

            // settings panel
            panelSettings.BackColor = Color.FromArgb(30, 30, 30);
            panelSettings.Location = new Point(0, 0);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new Size(920, 720);
            panelSettings.TabIndex = 3;
            panelSettings.Visible = false;

            chkDebugMode.AutoSize = true;
            chkDebugMode.Checked = true;
            chkDebugMode.CheckState = CheckState.Checked;
            chkDebugMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkDebugMode.ForeColor = Color.FromArgb(190, 190, 190);
            chkDebugMode.Location = new Point(20, 20);
            chkDebugMode.Name = "chkDebugMode";
            chkDebugMode.Size = new Size(107, 21);
            chkDebugMode.TabIndex = 17;
            chkDebugMode.Text = "Show console";
            chkDebugMode.UseVisualStyleBackColor = false;
            chkDebugMode.CheckedChanged += ChkDebugMode_CheckedChanged;

            // add page controls to panels
            panelDashboard.Controls.Add(lblTitle);
            panelDashboard.Controls.Add(divider);
            panelDashboard.Controls.Add(button1);

            panelDownloads.Controls.Add(lblUrl);
            panelDownloads.Controls.Add(txtSpotifyUrl);
            panelDownloads.Controls.Add(lblFolder);
            panelDownloads.Controls.Add(txtOutputFolder);
            panelDownloads.Controls.Add(btnBrowseFolder);
            panelDownloads.Controls.Add(lblScript);
            panelDownloads.Controls.Add(txtScriptPath);
            panelDownloads.Controls.Add(btnBrowseScript);
            panelDownloads.Controls.Add(chkWatch);
            panelDownloads.Controls.Add(btnDownload);
            panelDownloads.Controls.Add(btnFetchLyrics);
            panelDownloads.Controls.Add(btnStop);
            panelDownloads.Controls.Add(progressBar1);

            panelSearch.Controls.Add(lblSpotifyCredentials);
            panelSearch.Controls.Add(lblClientId);
            panelSearch.Controls.Add(txtClientId);
            panelSearch.Controls.Add(lblClientSecret);
            panelSearch.Controls.Add(txtClientSecret);
            panelSearch.Controls.Add(lblSearchTrack);
            panelSearch.Controls.Add(txtSearchTrack);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Controls.Add(lstSearchResults);

            panelSettings.Controls.Add(chkDebugMode);

            contentPanel.Controls.Add(panelDashboard);
            contentPanel.Controls.Add(panelDownloads);
            contentPanel.Controls.Add(panelSearch);
            contentPanel.Controls.Add(panelSettings);

            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(logBox);

            logBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            logBox.BackColor = Color.FromArgb(24, 24, 24);
            logBox.BorderStyle = BorderStyle.FixedSingle;
            logBox.Font = new Font("Cascadia Mono", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logBox.ForeColor = Color.FromArgb(0, 220, 130);
            logBox.Location = new Point(200, 620);
            logBox.Multiline = true;
            logBox.Name = "logBox";
            logBox.ReadOnly = true;
            logBox.ScrollBars = ScrollBars.Vertical;
            logBox.Size = new Size(700, 80);
            logBox.TabIndex = 14;
            logBox.Visible = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1100, 720);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(820, 620);
            Name = "Form1";
            Text = "LyricsDownloader";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel sidebarPanel;
        private Button btnNavDashboard;
        private Button btnNavDownloads;
        private Button btnNavSearch;
        private Button btnNavSettings;
        private Panel contentPanel;
        private Panel panelDashboard;
        private Panel panelDownloads;
        private Panel panelSearch;
        private Panel panelSettings;

        private Label lblTitle;
        private Button button1;
        private Panel divider;

        private Label lblSpotifyCredentials;
        private Label lblClientId;
        private TextBox txtClientId;
        private Label lblClientSecret;
        private TextBox txtClientSecret;
        private Label lblUrl;
        private TextBox txtSpotifyUrl;
        private Label lblSearchTrack;
        private TextBox txtSearchTrack;
        private Button btnSearch;
        private ListBox lstSearchResults;
        private Label lblFolder;
        private TextBox txtOutputFolder;
        private Button btnBrowseFolder;
        private Label lblScript;
        private TextBox txtScriptPath;
        private Button btnBrowseScript;
        private CheckBox chkWatch;
        private Button btnDownload;
        private Button btnFetchLyrics;
        private Button btnStop;
        private TextBox logBox;
        private CheckBox chkDebugMode;
        private ProgressBar progressBar1;
    }
}
