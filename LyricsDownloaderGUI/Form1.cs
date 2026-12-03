using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace LyricsDownloaderGUI
{
    public partial class Form1 : Form
    {
        private Process? currentProcess;
        private SpotifySearcher? spotifySearcher;
        private readonly Dictionary<string, SpotifyTrackResult> searchResultsMap = new();
        private readonly List<string> recentlyDownloadedSongs = new();

        private class AppSettings
        {
            public string SpotifyUrl { get; set; } = "";
            public string OutputFolder { get; set; } = "";
            public string ScriptPath { get; set; } = "";
            public bool WatchMode { get; set; } = false;
            public string SpotifyClientId { get; set; } = "";
            public string SpotifyClientSecret { get; set; } = "";
        }

        private static readonly string SettingsPath = Path.Combine(AppContext.BaseDirectory, "settings.json");
        private const string DefaultScriptPath = @"D:\From Disk D\Tomtom\Project\Lyrics\index.js";
        private const string DefaultOutputFolder = @"C:\Users\jozht\OneDrive\Documents\Spotify songs";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadSettings();
            ApplyRoundedCorners(btnDownload, 8);
            ApplyRoundedCorners(btnFetchLyrics, 8);
            ApplyRoundedCorners(btnStop, 8);
            ApplyRoundedCorners(btnBrowseFolder, 6);
            ApplyRoundedCorners(btnBrowseScript, 6);
            ApplyRoundedCorners(btnSearch, 6);
            ApplyRoundedCorners(btnNavDashboard, 8);
            ApplyRoundedCorners(btnNavDownloads, 8);
            ApplyRoundedCorners(btnNavSearch, 8);
            ApplyRoundedCorners(btnNavSettings, 8);
            ApplyRoundedCorners(button1, 10);

            ShowPage("dashboard");

            if (string.IsNullOrWhiteSpace(txtClientId.Text) || string.IsNullOrWhiteSpace(txtClientSecret.Text))
            {
                AppendLog("[INFO] Spotify credentials not configured yet. Enter them above, then click Search.");
            }
            else
            {
                AppendLog("[INFO] Spotify credentials loaded. Click Search to authenticate.");
            }
        }

        private void ShowPage(string pageName)
        {
            panelDashboard.Visible = false;
            panelDownloads.Visible = false;
            panelSearch.Visible = false;
            panelSettings.Visible = false;

            switch (pageName)
            {
                case "dashboard":
                    panelDashboard.Visible = true;
                    panelDashboard.BringToFront();
                    SetNavSelection(btnNavDashboard);
                    break;
                case "downloads":
                    panelDownloads.Visible = true;
                    panelDownloads.BringToFront();
                    SetNavSelection(btnNavDownloads);
                    break;
                case "search":
                    panelSearch.Visible = true;
                    panelSearch.BringToFront();
                    SetNavSelection(btnNavSearch);
                    break;
                case "settings":
                    panelSettings.Visible = true;
                    panelSettings.BringToFront();
                    SetNavSelection(btnNavSettings);
                    break;
            }
        }

        private void SetNavSelection(Button activeButton)
        {
            btnNavDashboard.BackColor = Color.FromArgb(25, 25, 28);
            btnNavDownloads.BackColor = Color.FromArgb(25, 25, 28);
            btnNavSearch.BackColor = Color.FromArgb(25, 25, 28);
            btnNavSettings.BackColor = Color.FromArgb(25, 25, 28);

            activeButton.BackColor = Color.FromArgb(52, 52, 58);
        }

        private void BtnNavDashboard_Click(object? sender, EventArgs e) => ShowPage("dashboard");
        private void BtnNavDownloads_Click(object? sender, EventArgs e) => ShowPage("downloads");
        private void BtnNavSearch_Click(object? sender, EventArgs e) => ShowPage("search");
        private void BtnNavSettings_Click(object? sender, EventArgs e) => ShowPage("settings");

        private static void ApplyRoundedCorners(Control control, int radius)
        {
            var rect = new Rectangle(0, 0, control.Width, control.Height);
            var path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }

        private void BtnBrowseFolder_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                txtOutputFolder.Text = dialog.SelectedPath;
        }

        private void BtnBrowseScript_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = "JavaScript file (*.js)|*.js" };
            if (dialog.ShowDialog() == DialogResult.OK)
                txtScriptPath.Text = dialog.FileName;
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            try
            {
                if (currentProcess != null && !currentProcess.HasExited)
                    currentProcess.Kill(true);
            }
            catch
            {
            }
        }

        private void AppendLog(string text)
        {
            if (logBox.InvokeRequired)
            {
                logBox.Invoke(new Action(() => AppendLog(text)));
                return;
            }

            logBox.AppendText(text + Environment.NewLine);
        }

        private void ToggleButtons(bool enabled)
        {
            if (btnDownload.InvokeRequired)
            {
                btnDownload.Invoke(new Action(() => ToggleButtons(enabled)));
                return;
            }

            btnDownload.Enabled = enabled;
            btnFetchLyrics.Enabled = enabled;
            btnStop.Enabled = !enabled;
            progressBar1.Visible = !enabled;
        }

        private void ChkDebugMode_CheckedChanged(object? sender, EventArgs e)
        {
            logBox.Visible = chkDebugMode.Checked;
        }

        private async System.Threading.Tasks.Task RunProcessAsync(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            psi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
            psi.EnvironmentVariables["PYTHONUTF8"] = "1";

            using var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
            currentProcess = process;

            process.OutputDataReceived += (s, e) => { if (e.Data != null) AppendLog(e.Data); };
            process.ErrorDataReceived += (s, e) => { if (e.Data != null) AppendLog("[ERR] " + e.Data); };

            try
            {
                process.Start();
            }
            catch (Exception ex)
            {
                AppendLog($"[ERR] Failed to start '{fileName}': {ex.Message}");
                AppendLog("Make sure it's installed and added to your PATH.");
                return;
            }

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync();
            AppendLog($"--- {fileName} exited with code {process.ExitCode} ---");
            currentProcess = null;
        }

        private async System.Threading.Tasks.Task<string> RunProcessAsyncWithCapture(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            psi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
            psi.EnvironmentVariables["PYTHONUTF8"] = "1";

            var outputBuilder = new System.Text.StringBuilder();

            using var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
            currentProcess = process;

            process.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    AppendLog(e.Data);
                    outputBuilder.AppendLine(e.Data);
                }
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    AppendLog("[ERR] " + e.Data);
                    outputBuilder.AppendLine(e.Data);
                }
            };

            try
            {
                process.Start();
            }
            catch (Exception ex)
            {
                AppendLog($"[ERR] Failed to start '{fileName}': {ex.Message}");
                AppendLog("Make sure it's installed and added to your PATH.");
                return "";
            }

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync();
            AppendLog($"--- {fileName} exited with code {process.ExitCode} ---");
            currentProcess = null;

            return outputBuilder.ToString();
        }

        private async void BtnDownload_Click(object? sender, EventArgs e)
        {
            string url = txtSpotifyUrl.Text.Trim();
            string outputFolder = txtOutputFolder.Text.Trim();

            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(outputFolder))
            {
                MessageBox.Show("Please fill in the Spotify URL and output folder.");
                return;
            }

            string outputTemplate = Path.Combine(outputFolder, "{artist}", "{album}", "{title}.{output-ext}");
            string args = $"download \"{url}\" --output \"{outputTemplate}\"";

            ToggleButtons(false);
            AppendLog($"> spotdl {args}");
            await RunProcessAsyncWithCapture("spotdl", args);
            ExtractDownloadedSongs(outputFolder, "");
            ToggleButtons(true);
        }

        private void ExtractDownloadedSongs(string outputFolder, string spotdlLog)
        {
            recentlyDownloadedSongs.Clear();

            try
            {
                var extensions = new[] { "*.mp3", "*.m4a", "*.flac", "*.wav", "*.aac" };
                var allFiles = new List<FileInfo>();

                foreach (var ext in extensions)
                {
                    var files = Directory.GetFiles(outputFolder, ext, SearchOption.AllDirectories);
                    allFiles.AddRange(files.Select(f => new FileInfo(f)));
                }

                var now = DateTime.Now;
                var recentFiles = allFiles
                    .Where(f => (now - f.LastWriteTime).TotalMinutes < 2)
                    .OrderByDescending(f => f.LastWriteTime)
                    .ToList();

                foreach (var file in recentFiles)
                {
                    recentlyDownloadedSongs.Add(file.FullName);
                    AppendLog($"[INFO] Tracked: {file.Name}");
                }

                if (recentFiles.Count > 0)
                    AppendLog($"[INFO] Found {recentFiles.Count} recently downloaded file(s)");
            }
            catch (Exception ex)
            {
                AppendLog($"[WARN] Could not extract download list: {ex.Message}");
            }
        }

        private DialogResult AskFetchScope()
        {
            if (recentlyDownloadedSongs.Count == 0)
            {
                AppendLog("[INFO] No recent downloads. Will scan entire folder.");
                return DialogResult.Cancel;
            }

            return MessageBox.Show(
                $"Found {recentlyDownloadedSongs.Count} recently downloaded song(s).\n\n" +
                "Click YES to fetch lyrics for only those songs.\n" +
                "Click NO to scan the entire folder.",
                "Fetch Lyrics - Choose Scope",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
        }

        private async void BtnFetchLyrics_Click(object? sender, EventArgs e)
        {
            string scriptPath = txtScriptPath.Text.Trim();
            string outputFolder = txtOutputFolder.Text.Trim();

            if (string.IsNullOrWhiteSpace(scriptPath) || string.IsNullOrWhiteSpace(outputFolder))
            {
                MessageBox.Show("Please set the lyrics script path and output folder.");
                return;
            }

            DialogResult scope = AskFetchScope();
            string targetFolder = outputFolder;
            string? tempFolder = null;

            if (scope == DialogResult.Yes && recentlyDownloadedSongs.Count > 0)
            {
                try
                {
                    AppendLog($"[INFO] Fetching lyrics for {recentlyDownloadedSongs.Count} recently downloaded song(s)...");
                    foreach (var song in recentlyDownloadedSongs)
                        AppendLog($"  → {Path.GetFileName(song)}");

                    tempFolder = Path.Combine(Path.GetTempPath(), $"LyricsTemp_{Guid.NewGuid()}");
                    Directory.CreateDirectory(tempFolder);
                    AppendLog($"[INFO] Using temp folder: {tempFolder}");

                    foreach (var songPath in recentlyDownloadedSongs)
                    {
                        try
                        {
                            var fileName = Path.GetFileName(songPath);
                            var destPath = Path.Combine(tempFolder, fileName);
                            File.Copy(songPath, destPath, overwrite: true);
                        }
                        catch (Exception ex)
                        {
                            AppendLog($"[WARN] Could not copy {Path.GetFileName(songPath)}: {ex.Message}");
                        }
                    }

                    targetFolder = tempFolder;
                }
                catch (Exception ex)
                {
                    AppendLog($"[ERR] Failed to create temp folder: {ex.Message}");
                    MessageBox.Show($"Error setting up temp folder: {ex.Message}");
                    return;
                }
            }
            else
            {
                AppendLog("[INFO] Scanning entire folder for lyrics...");
            }

            string watchFlag = chkWatch.Checked ? " --watch" : "";
            string args = $"\"{scriptPath}\" \"{targetFolder}\"{watchFlag}";

            ToggleButtons(false);
            AppendLog($"> node {args}");
            await RunProcessAsync("node", args);
            ToggleButtons(true);

            if (!string.IsNullOrEmpty(tempFolder) && Directory.Exists(tempFolder))
            {
                try
                {
                    Directory.Delete(tempFolder, recursive: true);
                    AppendLog("[INFO] Cleaned up temp folder");
                }
                catch (Exception ex)
                {
                    AppendLog($"[WARN] Could not delete temp folder: {ex.Message}");
                }
            }

            recentlyDownloadedSongs.Clear();
            AppendLog("[INFO] Ready for next download/fetch cycle.");
        }

        private async void BtnSearch_Click(object? sender, EventArgs e)
        {
            string clientId = txtClientId.Text.Trim();
            string clientSecret = txtClientSecret.Text.Trim();
            string query = txtSearchTrack.Text.Trim();

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                MessageBox.Show("Please enter your Spotify Client ID and Client Secret first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter a song name or artist to search.");
                return;
            }

            try
            {
                btnSearch.Enabled = false;
                AppendLog("Authenticating with Spotify...");
                spotifySearcher = new SpotifySearcher(clientId, clientSecret);
                await spotifySearcher.AuthenticateAsync();

                AppendLog($"Searching Spotify for: {query}...");
                var results = await spotifySearcher.SearchTracksAsync(query);

                lstSearchResults.Items.Clear();
                searchResultsMap.Clear();

                if (results.Count == 0)
                {
                    AppendLog("No results found.");
                    lstSearchResults.Items.Add("(No results found)");
                }
                else
                {
                    foreach (var result in results)
                    {
                        lstSearchResults.Items.Add(result);
                        searchResultsMap[result.ToString()] = result;
                    }
                    AppendLog($"Found {results.Count} results. Double-click to select.");
                }
            }
            catch (Exception ex)
            {
                AppendLog($"[ERR] Search failed: {ex.Message}");
                MessageBox.Show($"Spotify search error: {ex.Message}");
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        private void LstSearchResults_DoubleClick(object? sender, EventArgs e)
        {
            if (lstSearchResults.SelectedItem is SpotifyTrackResult result)
            {
                txtSpotifyUrl.Text = result.SpotifyUrl;
                AppendLog($"Selected: {result.TrackName} by {result.ArtistName}");
                lstSearchResults.Items.Clear();
                searchResultsMap.Clear();
                txtSearchTrack.Clear();
            }
        }

        private void LoadSettings()
        {
            txtScriptPath.Text = DefaultScriptPath;
            txtOutputFolder.Text = DefaultOutputFolder;

            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json);
                    if (settings != null)
                    {
                        txtSpotifyUrl.Text = settings.SpotifyUrl;

                        if (!string.IsNullOrWhiteSpace(settings.OutputFolder))
                            txtOutputFolder.Text = settings.OutputFolder;

                        chkWatch.Checked = settings.WatchMode;

                        if (!string.IsNullOrWhiteSpace(settings.ScriptPath))
                            txtScriptPath.Text = settings.ScriptPath;

                        if (!string.IsNullOrWhiteSpace(settings.SpotifyClientId))
                            txtClientId.Text = settings.SpotifyClientId;

                        if (!string.IsNullOrWhiteSpace(settings.SpotifyClientSecret))
                            txtClientSecret.Text = settings.SpotifyClientSecret;
                    }
                }
            }
            catch
            {
            }
        }

        private void SaveSettings()
        {
            try
            {
                var settingsDirectory = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrWhiteSpace(settingsDirectory) && !Directory.Exists(settingsDirectory))
                    Directory.CreateDirectory(settingsDirectory);

                var settings = new AppSettings
                {
                    SpotifyUrl = txtSpotifyUrl.Text,
                    OutputFolder = txtOutputFolder.Text,
                    ScriptPath = txtScriptPath.Text,
                    WatchMode = chkWatch.Checked,
                    SpotifyClientId = txtClientId.Text,
                    SpotifyClientSecret = txtClientSecret.Text
                };

                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving settings: {ex.Message}");
            }
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            string bravePath = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe";
            string url = "https://www.lyricsify.com/";

            if (File.Exists(bravePath))
                Process.Start(bravePath, url);
            else
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            ShowPage("dashboard");
        }
    }
}
