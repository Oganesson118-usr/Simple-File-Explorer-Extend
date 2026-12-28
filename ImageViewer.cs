using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Text.Json;

namespace SimpleFileExplorer
{
    public partial class ImageViewer : Form
    {
        private string currentFilePath;
        private List<string> imageFiles = new List<string>();
        private int currentIndex = -1;
        private float zoomFactor = 1.0f;
        private const float ZoomStep = 0.1f;
        private bool isFullScreen = false;
        private Point lastMousePos;
        private bool isDragging = false;

        // 控件
        private PictureBox pictureBox;
        private Panel imagePanel;
        private Panel controlPanel;
        private Panel topPanel;
        private Button btnPrev;
        private Button btnNext;
        private Button btnZoomIn;
        private Button btnZoomOut;
        private Button btnFit;
        private Button btnRotateLeft;
        private Button btnRotateRight;
        private Button btnFullScreen;
        private Label lblInfo;
        private Label lblIndex;
        private TrackBar trackZoom;
        private Timer slideshowTimer;
        private Button btnSlideshow;
        private bool isSlideshowRunning = false;
        private string currentLanguage = "zh-CN";

        public ImageViewer(string filePath)
        {
            currentFilePath = filePath;
            LoadLanguage();
            InitializeComponents();
            LoadImages();
            _ = ShowImageAsync();
            ApplyLanguage();
            ApplyTheme();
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
            this.Text = en ? "Image Viewer" : "图片查看器";
            btnPrev.Text = en ? "◀ Prev" : "◀ 上一张";
            btnNext.Text = en ? "Next ▶" : "下一张 ▶";
            btnZoomIn.Text = en ? "🔍+" : "放大 +";
            btnZoomOut.Text = en ? "🔍−" : "缩小 −";
            btnFit.Text = en ? "Fit" : "适应";
            btnRotateLeft.Text = en ? "↺" : "↺";
            btnRotateRight.Text = en ? "↻" : "↻";
            btnFullScreen.Text = en ? "⛶" : "⛶";
            btnSlideshow.Text = en ? "▶ Slideshow" : "▶ 幻灯片";
        }

        private void ApplyTheme()
        {
            bool isDark = (ThemeManager.CurrentTheme == ThemeManager.AppTheme.Dark);
            this.BackColor = isDark ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            this.ForeColor = isDark ? Color.FromArgb(220, 220, 220) : SystemColors.ControlText;
            controlPanel.BackColor = isDark ? Color.FromArgb(45, 45, 48) : SystemColors.Control;
            topPanel.BackColor = isDark ? Color.FromArgb(45, 45, 48) : SystemColors.Control;
            if (imagePanel != null) imagePanel.BackColor = isDark ? Color.FromArgb(20, 20, 20) : SystemColors.Window;
            if (pictureBox != null) pictureBox.BackColor = isDark ? Color.FromArgb(20, 20, 20) : SystemColors.Window;
            ThemeManager.ApplyThemeToControl(this, isDark);
        }

        private void InitializeComponents()
        {
            this.Size = new Size(900, 700);
            this.MinimumSize = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.KeyDown += ImageViewer_KeyDown;

            // 顶部面板（信息栏）
            topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 30;
            topPanel.BackColor = SystemColors.Control;

            lblInfo = new Label();
            lblInfo.Dock = DockStyle.Left;
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblInfo.Padding = new Padding(10, 0, 0, 0);
            lblInfo.AutoSize = false;
            lblInfo.Width = 400;
            lblInfo.Height = 30;

            lblIndex = new Label();
            lblIndex.Dock = DockStyle.Right;
            lblIndex.TextAlign = ContentAlignment.MiddleRight;
            lblIndex.Padding = new Padding(0, 0, 10, 0);
            lblIndex.AutoSize = false;
            lblIndex.Width = 150;
            lblIndex.Height = 30;

            topPanel.Controls.Add(lblInfo);
            topPanel.Controls.Add(lblIndex);

            // 图片显示区域
            pictureBox = new PictureBox();
            // 将 PictureBox 放到可滚动的面板中，便于缩放和平移
            imagePanel = new Panel();
            imagePanel.Dock = DockStyle.Fill;
            imagePanel.AutoScroll = true;
            imagePanel.BackColor = SystemColors.Window;

            pictureBox.SizeMode = PictureBoxSizeMode.Normal;
            pictureBox.BackColor = SystemColors.Window;
            pictureBox.Location = new Point(0, 0);
            pictureBox.MouseWheel += PictureBox_MouseWheel;
            imagePanel.MouseWheel += PictureBox_MouseWheel;
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;

            // 底部控制面板
            controlPanel = new Panel();
            controlPanel.Dock = DockStyle.Bottom;
            controlPanel.Height = 50;
            controlPanel.BackColor = SystemColors.Control;
            controlPanel.Padding = new Padding(5);

            btnPrev = new Button();
            btnPrev.Text = "◀ 上一张";
            btnPrev.Size = new Size(85, 35);
            btnPrev.Location = new Point(5, 8);
            btnPrev.Click += BtnPrev_Click;

            btnNext = new Button();
            btnNext.Text = "下一张 ▶";
            btnNext.Size = new Size(85, 35);
            btnNext.Location = new Point(95, 8);
            btnNext.Click += BtnNext_Click;

            btnZoomIn = new Button();
            btnZoomIn.Text = "🔍+";
            btnZoomIn.Size = new Size(50, 35);
            btnZoomIn.Location = new Point(200, 8);
            btnZoomIn.Click += BtnZoomIn_Click;

            btnZoomOut = new Button();
            btnZoomOut.Text = "🔍−";
            btnZoomOut.Size = new Size(50, 35);
            btnZoomOut.Location = new Point(255, 8);
            btnZoomOut.Click += BtnZoomOut_Click;

            btnFit = new Button();
            btnFit.Text = "适应";
            btnFit.Size = new Size(50, 35);
            btnFit.Location = new Point(310, 8);
            btnFit.Click += BtnFit_Click;

            btnRotateLeft = new Button();
            btnRotateLeft.Text = "↺";
            btnRotateLeft.Size = new Size(40, 35);
            btnRotateLeft.Location = new Point(380, 8);
            btnRotateLeft.Click += BtnRotateLeft_Click;

            btnRotateRight = new Button();
            btnRotateRight.Text = "↻";
            btnRotateRight.Size = new Size(40, 35);
            btnRotateRight.Location = new Point(425, 8);
            btnRotateRight.Click += BtnRotateRight_Click;

            btnFullScreen = new Button();
            btnFullScreen.Text = "⛶";
            btnFullScreen.Size = new Size(40, 35);
            btnFullScreen.Location = new Point(485, 8);
            btnFullScreen.Click += BtnFullScreen_Click;

            btnSlideshow = new Button();
            btnSlideshow.Text = "▶ 幻灯片";
            btnSlideshow.Size = new Size(85, 35);
            btnSlideshow.Location = new Point(540, 8);
            btnSlideshow.Click += BtnSlideshow_Click;

            trackZoom = new TrackBar();
            trackZoom.Minimum = 10;
            trackZoom.Maximum = 200;
            trackZoom.Value = 100;
            trackZoom.Size = new Size(120, 35);
            trackZoom.Location = new Point(640, 5);
            trackZoom.TickFrequency = 10;
            trackZoom.Scroll += TrackZoom_Scroll;

            controlPanel.Controls.Add(btnPrev);
            controlPanel.Controls.Add(btnNext);
            controlPanel.Controls.Add(btnZoomIn);
            controlPanel.Controls.Add(btnZoomOut);
            controlPanel.Controls.Add(btnFit);
            controlPanel.Controls.Add(btnRotateLeft);
            controlPanel.Controls.Add(btnRotateRight);
            controlPanel.Controls.Add(btnFullScreen);
            controlPanel.Controls.Add(btnSlideshow);
            controlPanel.Controls.Add(trackZoom);

            slideshowTimer = new Timer();
            slideshowTimer.Interval = 3000;
            slideshowTimer.Tick += SlideshowTimer_Tick;

            this.Controls.Add(imagePanel);
            this.Controls.Add(topPanel);
            this.Controls.Add(controlPanel);

            imagePanel.Controls.Add(pictureBox);

            this.MouseWheel += ImageViewer_MouseWheel;
        }

        private void LoadImages()
        {
            string directory = Path.GetDirectoryName(currentFilePath);
            string[] supportedExts = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".ico", ".webp" };
            var files = Directory.GetFiles(directory, "*.*");
            imageFiles.Clear();
            foreach (string file in files)
            {
                string ext = Path.GetExtension(file).ToLower();
                if (Array.Exists(supportedExts, e => e == ext))
                {
                    imageFiles.Add(file);
                }
            }
            currentIndex = imageFiles.IndexOf(currentFilePath);
            if (currentIndex < 0) currentIndex = 0;
        }

        private async Task ShowImageAsync()
        {
            if (imageFiles.Count == 0 || currentIndex < 0 || currentIndex >= imageFiles.Count)
            {
                pictureBox.Image = null;
                lblInfo.Text = IsEnglish() ? "No image found" : "未找到图片";
                lblIndex.Text = "";
                return;
            }

            currentFilePath = imageFiles[currentIndex];
            try
            {
                byte[] data = await Task.Run(() => File.ReadAllBytes(currentFilePath));
                Image img;
                using (var ms = new MemoryStream(data))
                {
                    img = Image.FromStream(ms);
                    // clone to detach underlying stream
                    img = (Image)img.Clone();
                }
                pictureBox.Image = img;
                string fileName = Path.GetFileName(currentFilePath);
                lblInfo.Text = $"{fileName}  ({pictureBox.Image.Width} × {pictureBox.Image.Height})";
                lblIndex.Text = $"{currentIndex + 1} / {imageFiles.Count}";
                this.Text = $"图片查看器 - {fileName}";
                UpdateButtons();
                ResetZoom();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法加载图片：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButtons()
        {
            btnPrev.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < imageFiles.Count - 1;
            if (isSlideshowRunning)
            {
                btnSlideshow.Text = IsEnglish() ? "⏹ Stop" : "⏹ 停止";
            }
            else
            {
                btnSlideshow.Text = IsEnglish() ? "▶ Slideshow" : "▶ 幻灯片";
            }
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                _ = ShowImageAsync();
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < imageFiles.Count - 1)
            {
                currentIndex++;
                _ = ShowImageAsync();
            }
        }

        private void BtnZoomIn_Click(object sender, EventArgs e)
        {
            ZoomImage(1 + ZoomStep);
        }

        private void BtnZoomOut_Click(object sender, EventArgs e)
        {
            ZoomImage(1 - ZoomStep);
        }

        private void ZoomImage(float factor)
        {
            if (pictureBox.Image == null) return;
            zoomFactor *= factor;
            zoomFactor = Math.Max(0.1f, Math.Min(5.0f, zoomFactor));
            int trackValue = (int)(zoomFactor * 100);
            trackValue = Math.Max(trackZoom.Minimum, Math.Min(trackZoom.Maximum, trackValue));
            trackZoom.Value = trackValue;
            ApplyZoom();
        }

        private void ApplyZoom()
        {
            if (pictureBox.Image == null || imagePanel == null) return;
            // 按图片真实尺寸 * 缩放系数来设置 PictureBox 大小，imagePanel 提供滚动
            int newWidth = (int)(pictureBox.Image.Width * zoomFactor);
            int newHeight = (int)(pictureBox.Image.Height * zoomFactor);
            // 限制最小/最大尺寸
            newWidth = Math.Max(1, Math.Min(8000, newWidth));
            newHeight = Math.Max(1, Math.Min(8000, newHeight));
            // 记录当前滚动偏移以在缩放后尽量保持视野位置
            var prevScroll = imagePanel.AutoScrollPosition;
            pictureBox.Size = new Size(newWidth, newHeight);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            // 应用之前的滚动位置（注意 AutoScrollPosition 使用负值）
            imagePanel.AutoScrollPosition = new Point(-prevScroll.X, -prevScroll.Y);
            // 如果图片小于面板可见区域，则将其居中显示
            if (pictureBox.Width < imagePanel.ClientSize.Width)
                pictureBox.Left = (imagePanel.ClientSize.Width - pictureBox.Width) / 2;
            else
                pictureBox.Left = 0;
            if (pictureBox.Height < imagePanel.ClientSize.Height)
                pictureBox.Top = (imagePanel.ClientSize.Height - pictureBox.Height) / 2;
            else
                pictureBox.Top = 0;
        }

        private void ResetZoom()
        {
            if (pictureBox.Image == null || imagePanel == null) return;
            // 计算适应面板的缩放比例，但不放大超过原始大小
            float fitScaleW = (float)imagePanel.ClientSize.Width / pictureBox.Image.Width;
            float fitScaleH = (float)imagePanel.ClientSize.Height / pictureBox.Image.Height;
            float fitScale = Math.Min(fitScaleW, fitScaleH);
            if (float.IsInfinity(fitScale) || fitScale <= 0) fitScale = 1.0f;
            zoomFactor = Math.Min(1.0f, fitScale);
            int val = (int)(zoomFactor * 100);
            trackZoom.Value = Math.Max(trackZoom.Minimum, Math.Min(trackZoom.Maximum, val));
            ApplyZoom();
        }

        private void BtnFit_Click(object sender, EventArgs e)
        {
            ResetZoom();
        }

        private void TrackZoom_Scroll(object sender, EventArgs e)
        {
            zoomFactor = trackZoom.Value / 100f;
            if (pictureBox.Image != null)
            {
                ApplyZoom();
            }
        }

        private void PictureBox_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                ZoomImage(1 + ZoomStep);
            else if (e.Delta < 0)
                ZoomImage(1 - ZoomStep);
        }

        private void ImageViewer_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                ZoomImage(1 + ZoomStep);
            else if (e.Delta < 0)
                ZoomImage(1 - ZoomStep);
        }

        private void BtnRotateLeft_Click(object sender, EventArgs e)
        {
            RotateImage(-90);
        }

        private void BtnRotateRight_Click(object sender, EventArgs e)
        {
            RotateImage(90);
        }

        private void RotateImage(int angle)
        {
            if (pictureBox.Image == null) return;
            var img = pictureBox.Image;
            img.RotateFlip(angle == 90 ? RotateFlipType.Rotate90FlipNone : RotateFlipType.Rotate270FlipNone);
            pictureBox.Image = img;
            lblInfo.Text = $"{Path.GetFileName(currentFilePath)}  ({img.Width} × {img.Height})";
            // 旋转后更新显示尺寸
            ApplyZoom();
        }

        private void BtnFullScreen_Click(object sender, EventArgs e)
        {
            isFullScreen = !isFullScreen;
            if (isFullScreen)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                controlPanel.Visible = false;
                topPanel.Visible = false;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.WindowState = FormWindowState.Normal;
                controlPanel.Visible = true;
                topPanel.Visible = true;
            }
        }

        private void BtnSlideshow_Click(object sender, EventArgs e)
        {
            isSlideshowRunning = !isSlideshowRunning;
            if (isSlideshowRunning)
            {
                slideshowTimer.Start();
                btnSlideshow.Text = IsEnglish() ? "⏹ Stop" : "⏹ 停止";
            }
            else
            {
                slideshowTimer.Stop();
                btnSlideshow.Text = IsEnglish() ? "▶ Slideshow" : "▶ 幻灯片";
            }
        }

        private void SlideshowTimer_Tick(object sender, EventArgs e)
        {
            if (currentIndex < imageFiles.Count - 1)
            {
                currentIndex++;
                _ = ShowImageAsync();
            }
            else
            {
                currentIndex = 0;
                _ = ShowImageAsync();
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastMousePos = e.Location;
                pictureBox.Cursor = Cursors.SizeAll;
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && imagePanel != null)
            {
                int dx = e.X - lastMousePos.X;
                int dy = e.Y - lastMousePos.Y;
                // AutoScrollPosition 使用负值表示当前滚动坐标
                int newX = -imagePanel.AutoScrollPosition.X - dx;
                int newY = -imagePanel.AutoScrollPosition.Y - dy;
                imagePanel.AutoScrollPosition = new Point(newX, newY);
                lastMousePos = e.Location;
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            pictureBox.Cursor = Cursors.Default;
        }

        private void ImageViewer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
                BtnPrev_Click(null, null);
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
                BtnNext_Click(null, null);
            else if (e.KeyCode == Keys.F)
                BtnFullScreen_Click(null, null);
            else if (e.KeyCode == Keys.Escape)
            {
                if (isFullScreen)
                    BtnFullScreen_Click(null, null);
                else
                    this.Close();
            }
            else if (e.KeyCode == Keys.R)
                BtnRotateRight_Click(null, null);
            else if (e.Control && e.KeyCode == Keys.S)
                BtnSlideshow_Click(null, null);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            slideshowTimer.Stop();
            base.OnFormClosing(e);
        }
    }
}
