using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LibVLCSharp.Shared;

namespace SimpleFileExplorer
{
    public partial class VideoPlayer : Form
    {
        private List<string> playlist = new List<string>();
        private int currentIndex = -1;
        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        private System.Windows.Forms.Timer progressTimer;
        private bool isDragging = false;
        private bool isFullscreen = false;
        private FormBorderStyle prevBorderStyle;
        private FormWindowState prevWindowState;
        private bool prevPanel1Collapsed;

        public VideoPlayer(string filePath = null)
        {
            InitializeComponent();
            Core.Initialize();
            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);
            videoView.MediaPlayer = _mediaPlayer;

            SetupTimer();
            // 初始化音量滑块到播放器当前音量
            try
            {
                trackVolume.Value = _mediaPlayer.Volume;
            }
            catch { trackVolume.Value = 80; }

            LoadPlaylist(filePath);

            if (!string.IsNullOrEmpty(filePath))
            {
                PlayFile(filePath);
            }
        }

        private void LoadPlaylist(string filePath)
        {
            playlist.Clear();
            listBoxPlaylist.Items.Clear();

            string directory = string.IsNullOrEmpty(filePath) ? Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) : Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
                directory = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);

            string[] supported = { ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".webm", ".flv" };
            var files = Directory.GetFiles(directory, "*.*")
                .Where(f => Array.Exists(supported, e => e == Path.GetExtension(f).ToLower()))
                .ToList();

            foreach (var f in files)
            {
                playlist.Add(f);
                listBoxPlaylist.Items.Add(Path.GetFileName(f));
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
        }

        private void PlayFile(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    return;

                var media = new Media(_libVLC, new Uri(path));
                // 为当前媒体设置更低的缓存和启用硬件加速选项
                try
                {
                    media.AddOption(":file-caching=300");
                    media.AddOption(":network-caching=300");
                    media.AddOption(":avcodec-hw=dxva2");
                    media.AddOption(":drop-late-frames");
                }
                catch { }

                _mediaPlayer.Play(media);
                lblNowPlaying.Text = Path.GetFileName(path);
                // 启动进度定时器
                progressTimer?.Start();
                // 设置初始音量
                try { _mediaPlayer.Volume = trackVolume.Value; } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法播放视频：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupTimer()
        {
            progressTimer = new System.Windows.Forms.Timer();
            // 更短的更新间隔以提高进度和时间显示的响应性，同时不会造成过高开销
            progressTimer.Interval = 200;
            progressTimer.Tick += ProgressTimer_Tick;
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (_mediaPlayer == null || isDragging) return;
                long length = _mediaPlayer.Length; // ms
                long time = _mediaPlayer.Time; // ms
                if (length > 0)
                {
                    double pos = (double)time / length;
                    int val = (int)(pos * trackProgress.Maximum);
                    if (val < 0) val = 0; if (val > trackProgress.Maximum) val = trackProgress.Maximum;
                    trackProgress.Value = val;
                    lblCurrentTime.Text = TimeSpan.FromMilliseconds(time).ToString(@"mm\:ss");
                    lblTotalTime.Text = TimeSpan.FromMilliseconds(length).ToString(@"mm\:ss");
                }
            }
            catch { }
        }

        private void btnFullscreen_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isFullscreen)
                {
                    // enter fullscreen
                    prevBorderStyle = this.FormBorderStyle;
                    prevWindowState = this.WindowState;
                    prevPanel1Collapsed = splitContainerMain.Panel1Collapsed;
                    splitContainerMain.Panel1Collapsed = true;
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Maximized;
                    // hide controls to leave only video
                    flowButtons.Visible = false;
                    lblNowPlaying.Visible = false;
                    this.TopMost = true;
                    isFullscreen = true;
                }
                else
                {
                    // exit fullscreen
                    splitContainerMain.Panel1Collapsed = prevPanel1Collapsed;
                    this.FormBorderStyle = prevBorderStyle;
                    this.WindowState = prevWindowState;
                    flowButtons.Visible = true;
                    lblNowPlaying.Visible = true;
                    this.TopMost = false;
                    isFullscreen = false;
                }
            }
            catch { }
        }

        private void TrackProgress_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            isDragging = true;
        }

        private void TrackProgress_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
                isDragging = false;
                if (_mediaPlayer == null) return;
                double pos = (double)trackProgress.Value / trackProgress.Maximum;
                if (pos < 0) pos = 0; if (pos > 1) pos = 1;
                _mediaPlayer.Position = (float)pos;
            }
            catch { }
        }

        private void TrackProgress_Scroll(object sender, EventArgs e)
        {
            if (isDragging) return; // will be handled on mouse up
        }

        private void TrackVolume_Scroll(object sender, EventArgs e)
        {
            try
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.Volume = trackVolume.Value;
            }
            catch { }
        }

        private void ListBoxPlaylist_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxPlaylist.SelectedIndex >= 0 && listBoxPlaylist.SelectedIndex < playlist.Count)
            {
                currentIndex = listBoxPlaylist.SelectedIndex;
                PlayFile(playlist[currentIndex]);
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (_mediaPlayer == null) return;
            if (!_mediaPlayer.IsPlaying && currentIndex >= 0 && currentIndex < playlist.Count)
                PlayFile(playlist[currentIndex]);
            else
                _mediaPlayer.Play();
        }

        private void btnPlayUrl_Click(object sender, EventArgs e)
        {
            try
            {
                string url = txtUrl?.Text?.Trim();
                if (string.IsNullOrEmpty(url)) return;
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    MessageBox.Show("请输入有效的 http/https URL", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // 停止当前播放并直接播放网络媒体
                try { _mediaPlayer?.Stop(); } catch { }
                PlayFile(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法播放 URL：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _mediaPlayer?.Pause();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _mediaPlayer?.Stop();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;
            currentIndex = (currentIndex + 1) % playlist.Count;
            listBoxPlaylist.SelectedIndex = currentIndex;
            PlayFile(playlist[currentIndex]);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;
            currentIndex = (currentIndex - 1 + playlist.Count) % playlist.Count;
            listBoxPlaylist.SelectedIndex = currentIndex;
            PlayFile(playlist[currentIndex]);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            progressTimer?.Stop();
            progressTimer?.Dispose();
            _mediaPlayer?.Stop();
            _mediaPlayer?.Dispose();
            _libVLC?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
