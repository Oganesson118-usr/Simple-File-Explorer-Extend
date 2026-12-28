using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Text.Json;
using NAudio.Wave;
using NAudio.Vorbis;

namespace SimpleFileExplorer
{
    public partial class AudioPlayer : Form
    {
        private List<string> playlist = new List<string>();
        private int currentIndex = -1;
        private WaveOutEvent outputDevice;
        private WaveStream audioFile;
        private Timer progressTimer;
        private bool isDragging = false;
        private string currentLanguage = "zh-CN";
        private bool isClosing = false;

        public AudioPlayer(string filePath = null)
        {
            InitializeComponent();
            LoadLanguage();
            LoadPlaylist(filePath);
            ApplyLanguage();
            ApplyTheme();
            SetupTimer();

            if (!string.IsNullOrEmpty(filePath))
            {
                PlayFile(filePath);
            }
        }

        private void LoadLanguage()
        {
            string configFile = "UserSettings.json";
            try
            {
                if (File.Exists(configFile))
                {
                    string json = File.ReadAllText(configFile);
                    var config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config != null && config.ContainsKey("Language"))
                        currentLanguage = config["Language"];
                }
            }
            catch { currentLanguage = "zh-CN"; }
        }

        private bool IsEnglish() => currentLanguage == "en-US";

        private void ApplyLanguage()
        {
            bool en = IsEnglish();
            this.Text = en ? "Music Player" : "音乐播放器";
            lblVolume.Text = en ? "Volume" : "音量";
            lblNowPlaying.Text = en ? "Not playing" : "未播放";
        }

        private void ApplyTheme()
        {
            bool isDark = (ThemeManager.CurrentTheme == ThemeManager.AppTheme.Dark);
            this.BackColor = isDark ? System.Drawing.Color.FromArgb(30, 30, 30) : System.Drawing.SystemColors.Control;
            ThemeManager.ApplyThemeToControl(this, isDark);
        }

        private void SetupTimer()
        {
            progressTimer = new Timer();
            progressTimer.Interval = 500;
            progressTimer.Tick += ProgressTimer_Tick;
        }

        private void LoadPlaylist(string filePath)
        {
            playlist.Clear();
            listBoxPlaylist.Items.Clear();

            string directory = string.IsNullOrEmpty(filePath) ? Environment.GetFolderPath(Environment.SpecialFolder.MyMusic) : Path.GetDirectoryName(filePath);

            if (!Directory.Exists(directory))
                directory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);

            string[] supportedExts = { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a" };
            var files = Directory.GetFiles(directory, "*.*")
                .Where(f => Array.Exists(supportedExts, e => e == Path.GetExtension(f).ToLower()))
                .ToList();

            foreach (string file in files)
            {
                playlist.Add(file);
                listBoxPlaylist.Items.Add(Path.GetFileName(file));
            }

            if (!string.IsNullOrEmpty(filePath) && playlist.Contains(filePath))
            {
                currentIndex = playlist.IndexOf(filePath);
                listBoxPlaylist.SelectedIndex = currentIndex;
            }
            else if (playlist.Count > 0)
            {
                currentIndex = 0;
                listBoxPlaylist.SelectedIndex = 0;
            }
            else
            {
                currentIndex = -1;
                lblNowPlaying.Text = IsEnglish() ? "No audio files found" : "未找到音频文件";
            }
        }

        private void PlayFile(string filePath)
        {
            try
            {
                StopPlayback();

                string ext = Path.GetExtension(filePath).ToLower();

                if (ext == ".ogg")
                {
                    audioFile = new VorbisWaveReader(filePath);
                }
                else if (ext == ".mp3" || ext == ".wav" || ext == ".wma" || ext == ".m4a")
                {
                    audioFile = new AudioFileReader(filePath);
                }
                else
                {
                    MessageBox.Show($"不支持的文件格式：{ext}", IsEnglish() ? "Error" : "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                outputDevice = new WaveOutEvent();
                outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;
                outputDevice.Init(audioFile);
                outputDevice.Play();

                btnPlay.Enabled = false;
                btnPause.Enabled = true;
                btnStop.Enabled = true;

                trackProgress.Maximum = (int)audioFile.TotalTime.TotalSeconds;
                trackProgress.Value = 0;

                lblNowPlaying.Text = Path.GetFileName(filePath);
                lblTotalTime.Text = audioFile.TotalTime.ToString(@"mm\:ss");
                lblCurrentTime.Text = "00:00";

                progressTimer.Start();
                UpdatePlaylistSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法播放文件：{ex.Message}", IsEnglish() ? "Error" : "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopPlayback()
        {
            progressTimer?.Stop();
            if (outputDevice != null)
            {
                outputDevice.PlaybackStopped -= OutputDevice_PlaybackStopped;
                outputDevice.Stop();
                outputDevice.Dispose();
                outputDevice = null;
            }
            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }
            btnPlay.Enabled = true;
            btnPause.Enabled = false;
            btnStop.Enabled = false;
            trackProgress.Value = 0;
            lblCurrentTime.Text = "00:00";
            lblNowPlaying.Text = IsEnglish() ? "Stopped" : "已停止";
        }

        private void OutputDevice_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (isClosing || this.IsDisposed || !this.IsHandleCreated)
                return;

            try
            {
                this.Invoke(new Action(() =>
                {
                    if (isClosing || this.IsDisposed) return;

                    if (currentIndex < playlist.Count - 1 && playlist.Count > 0)
                    {
                        currentIndex++;
                        PlayFile(playlist[currentIndex]);
                    }
                    else
                    {
                        btnPlay.Enabled = true;
                        btnPause.Enabled = false;
                        btnStop.Enabled = false;
                        trackProgress.Value = 0;
                        lblCurrentTime.Text = "00:00";
                        lblNowPlaying.Text = IsEnglish() ? "Playback finished" : "播放结束";
                    }
                }));
            }
            catch (InvalidOperationException) { }
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            if (isClosing || this.IsDisposed || !this.IsHandleCreated) return;

            if (!isDragging && audioFile != null && outputDevice != null)
            {
                double seconds = audioFile.CurrentTime.TotalSeconds;
                trackProgress.Value = Math.Min((int)seconds, trackProgress.Maximum);
                lblCurrentTime.Text = audioFile.CurrentTime.ToString(@"mm\:ss");
            }
        }

        private void UpdatePlaylistSelection()
        {
            if (currentIndex >= 0 && currentIndex < listBoxPlaylist.Items.Count)
            {
                listBoxPlaylist.SelectedIndex = currentIndex;
                listBoxPlaylist.TopIndex = Math.Max(0, currentIndex - 5);
            }
        }

        private void PlaySelected()
        {
            if (listBoxPlaylist.SelectedItem == null && playlist.Count > 0)
            {
                listBoxPlaylist.SelectedIndex = 0;
            }
            if (listBoxPlaylist.SelectedItem != null)
            {
                int idx = listBoxPlaylist.SelectedIndex;
                if (idx >= 0 && idx < playlist.Count)
                {
                    currentIndex = idx;
                    PlayFile(playlist[currentIndex]);
                }
            }
        }

        // ===== 事件处理 =====

        private void ListBoxPlaylist_DoubleClick(object sender, EventArgs e)
        {
            PlaySelected();
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (audioFile == null && playlist.Count > 0)
            {
                PlaySelected();
                return;
            }
            if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Paused)
            {
                outputDevice.Play();
                btnPlay.Enabled = false;
                btnPause.Enabled = true;
                progressTimer.Start();
            }
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
            {
                outputDevice.Pause();
                btnPlay.Enabled = true;
                btnPause.Enabled = false;
                progressTimer.Stop();
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            StopPlayback();
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                PlayFile(playlist[currentIndex]);
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < playlist.Count - 1)
            {
                currentIndex++;
                PlayFile(playlist[currentIndex]);
            }
        }

        private void TrackProgress_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                isDragging = true;
                double seconds = trackProgress.Value;
                audioFile.CurrentTime = TimeSpan.FromSeconds(seconds);
                lblCurrentTime.Text = audioFile.CurrentTime.ToString(@"mm\:ss");
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (isDragging)
            {
                isDragging = false;
                if (audioFile != null && trackProgress.Value >= 0)
                {
                    audioFile.CurrentTime = TimeSpan.FromSeconds(trackProgress.Value);
                }
            }
        }

        private void TrackVolume_Scroll(object sender, EventArgs e)
        {
            if (outputDevice != null)
            {
                outputDevice.Volume = trackVolume.Value / 100f;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isClosing = true;
            progressTimer?.Stop();
            StopPlayback();
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space)
            {
                if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
                    BtnPause_Click(null, null);
                else
                    BtnPlay_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void lblVolume_Click(object sender, EventArgs e)
        {

        }

        private void lblNowPlaying_Click(object sender, EventArgs e)
        {

        }
    }
}
