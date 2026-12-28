namespace SimpleFileExplorer
{
    partial class VideoPlayer
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.ListBox listBoxPlaylist;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private LibVLCSharp.WinForms.VideoView videoView;
        private System.Windows.Forms.Label lblNowPlaying;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnFullscreen;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.TrackBar trackProgress;
        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.Label lblTotalTime;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Button btnPlayUrl;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            splitContainerMain = new System.Windows.Forms.SplitContainer();
            listBoxPlaylist = new System.Windows.Forms.ListBox();
            panelRight = new System.Windows.Forms.Panel();
            tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            videoView = new LibVLCSharp.WinForms.VideoView();
            lblNowPlaying = new System.Windows.Forms.Label();
            flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            btnPrev = new System.Windows.Forms.Button();
            btnPlay = new System.Windows.Forms.Button();
            btnPause = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            btnNext = new System.Windows.Forms.Button();
            lblVolume = new System.Windows.Forms.Label();
            trackVolume = new System.Windows.Forms.TrackBar();
            txtUrl = new System.Windows.Forms.TextBox();
            btnPlayUrl = new System.Windows.Forms.Button();
            pnlProgress = new System.Windows.Forms.Panel();
            tbl = new System.Windows.Forms.TableLayoutPanel();
            lblCurrentTime = new System.Windows.Forms.Label();
            trackProgress = new System.Windows.Forms.TrackBar();
            lblTotalTime = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            panelRight.SuspendLayout();
            tableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)videoView).BeginInit();
            flowButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackVolume).BeginInit();
            pnlProgress.SuspendLayout();
            tbl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackProgress).BeginInit();
            SuspendLayout();
            // 
            // splitContainerMain
            // 
            splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainerMain.Location = new System.Drawing.Point(0, 0);
            splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            splitContainerMain.Panel1.Controls.Add(listBoxPlaylist);
            // 
            // splitContainerMain.Panel2
            // 
            splitContainerMain.Panel2.Controls.Add(panelRight);
            splitContainerMain.Size = new System.Drawing.Size(1248, 500);
            splitContainerMain.SplitterDistance = 312;
            splitContainerMain.TabIndex = 0;
            // 
            // listBoxPlaylist
            // 
            listBoxPlaylist.Dock = System.Windows.Forms.DockStyle.Fill;
            listBoxPlaylist.FormattingEnabled = true;
            listBoxPlaylist.Location = new System.Drawing.Point(0, 0);
            listBoxPlaylist.Name = "listBoxPlaylist";
            listBoxPlaylist.Size = new System.Drawing.Size(312, 500);
            listBoxPlaylist.TabIndex = 0;
            listBoxPlaylist.DoubleClick += ListBoxPlaylist_DoubleClick;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(tableLayoutPanel);
            panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            panelRight.Location = new System.Drawing.Point(0, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new System.Drawing.Size(932, 500);
            panelRight.TabIndex = 0;
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 1;
            tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel.Controls.Add(videoView, 0, 0);
            tableLayoutPanel.Controls.Add(lblNowPlaying, 0, 2);
            tableLayoutPanel.Controls.Add(flowButtons, 0, 3);
            tableLayoutPanel.Controls.Add(pnlProgress, 0, 1);
            tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.Padding = new System.Windows.Forms.Padding(10);
            tableLayoutPanel.RowCount = 4;
            tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel.Size = new System.Drawing.Size(932, 500);
            tableLayoutPanel.TabIndex = 0;
            // 
            // videoView
            // 
            videoView.BackColor = System.Drawing.Color.Black;
            videoView.Dock = System.Windows.Forms.DockStyle.Fill;
            videoView.Location = new System.Drawing.Point(13, 13);
            videoView.MediaPlayer = null;
            videoView.Name = "videoView";
            videoView.Size = new System.Drawing.Size(906, 272);
            videoView.TabIndex = 0;
            videoView.Text = "videoView";
            // 
            // lblNowPlaying
            // 
            lblNowPlaying.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNowPlaying.Location = new System.Drawing.Point(13, 402);
            lblNowPlaying.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            lblNowPlaying.Name = "lblNowPlaying";
            lblNowPlaying.Size = new System.Drawing.Size(906, 23);
            lblNowPlaying.TabIndex = 1;
            lblNowPlaying.Text = "未播放";
            lblNowPlaying.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowButtons
            // 
            flowButtons.Anchor = System.Windows.Forms.AnchorStyles.None;
            flowButtons.AutoSize = true;
            flowButtons.Controls.Add(btnPrev);
            flowButtons.Controls.Add(btnPlay);
            flowButtons.Controls.Add(btnPause);
            flowButtons.Controls.Add(btnStop);
            flowButtons.Controls.Add(btnNext);
            flowButtons.Controls.Add(lblVolume);
            flowButtons.Controls.Add(trackVolume);
            flowButtons.Controls.Add(txtUrl);
            flowButtons.Controls.Add(btnPlayUrl);
            flowButtons.Location = new System.Drawing.Point(18, 436);
            flowButtons.Name = "flowButtons";
            flowButtons.Size = new System.Drawing.Size(896, 51);
            flowButtons.TabIndex = 2;
            flowButtons.WrapContents = false;
            // 
            // btnPrev
            // 
            btnPrev.Location = new System.Drawing.Point(3, 3);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new System.Drawing.Size(75, 30);
            btnPrev.TabIndex = 2;
            btnPrev.Text = "上一个";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnPlay
            // 
            btnPlay.Location = new System.Drawing.Point(84, 3);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new System.Drawing.Size(75, 30);
            btnPlay.TabIndex = 3;
            btnPlay.Text = "播放";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new System.Drawing.Point(165, 3);
            btnPause.Name = "btnPause";
            btnPause.Size = new System.Drawing.Size(75, 30);
            btnPause.TabIndex = 4;
            btnPause.Text = "暂停";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new System.Drawing.Point(246, 3);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(75, 30);
            btnStop.TabIndex = 5;
            btnStop.Text = "停止";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new System.Drawing.Point(327, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new System.Drawing.Size(75, 30);
            btnNext.TabIndex = 6;
            btnNext.Text = "下一个";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblVolume
            // 
            lblVolume.AutoSize = true;
            lblVolume.Location = new System.Drawing.Point(408, 0);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new System.Drawing.Size(32, 17);
            lblVolume.TabIndex = 11;
            lblVolume.Text = "音量";
            lblVolume.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trackVolume
            // 
            trackVolume.Location = new System.Drawing.Point(446, 3);
            trackVolume.Maximum = 100;
            trackVolume.Name = "trackVolume";
            trackVolume.Size = new System.Drawing.Size(120, 45);
            trackVolume.TabIndex = 12;
            trackVolume.TickStyle = System.Windows.Forms.TickStyle.None;
            trackVolume.Value = 80;
            trackVolume.Scroll += TrackVolume_Scroll;
            // 
            // txtUrl
            // 
            txtUrl.Location = new System.Drawing.Point(572, 3);
            txtUrl.Name = "txtUrl";
            txtUrl.PlaceholderText = "http://...";
            txtUrl.Size = new System.Drawing.Size(240, 23);
            txtUrl.TabIndex = 9;
            // 
            // btnPlayUrl
            // 
            btnPlayUrl.Location = new System.Drawing.Point(818, 3);
            btnPlayUrl.Name = "btnPlayUrl";
            btnPlayUrl.Size = new System.Drawing.Size(75, 30);
            btnPlayUrl.TabIndex = 10;
            btnPlayUrl.Text = "播放URL";
            btnPlayUrl.UseVisualStyleBackColor = true;
            btnPlayUrl.Click += btnPlayUrl_Click;
            // 
            // pnlProgress
            // 
            pnlProgress.Controls.Add(tbl);
            pnlProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlProgress.Location = new System.Drawing.Point(13, 291);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            pnlProgress.Size = new System.Drawing.Size(906, 100);
            pnlProgress.TabIndex = 3;
            // 
            // tbl
            // 
            tbl.ColumnCount = 3;
            tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tbl.Controls.Add(lblCurrentTime, 0, 0);
            tbl.Controls.Add(trackProgress, 1, 0);
            tbl.Controls.Add(lblTotalTime, 2, 0);
            tbl.Dock = System.Windows.Forms.DockStyle.Fill;
            tbl.Location = new System.Drawing.Point(0, 6);
            tbl.Name = "tbl";
            tbl.RowCount = 1;
            tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tbl.Size = new System.Drawing.Size(906, 88);
            tbl.TabIndex = 0;
            // 
            // lblCurrentTime
            // 
            lblCurrentTime.AutoSize = true;
            lblCurrentTime.Location = new System.Drawing.Point(3, 0);
            lblCurrentTime.Name = "lblCurrentTime";
            lblCurrentTime.Size = new System.Drawing.Size(35, 17);
            lblCurrentTime.TabIndex = 0;
            lblCurrentTime.Text = "00:00";
            // 
            // trackProgress
            // 
            trackProgress.Location = new System.Drawing.Point(44, 3);
            trackProgress.Maximum = 1000;
            trackProgress.Name = "trackProgress";
            trackProgress.Size = new System.Drawing.Size(818, 45);
            trackProgress.TabIndex = 0;
            trackProgress.TickStyle = System.Windows.Forms.TickStyle.None;
            trackProgress.Scroll += TrackProgress_Scroll;
            trackProgress.MouseDown += TrackProgress_MouseDown;
            trackProgress.MouseUp += TrackProgress_MouseUp;
            // 
            // lblTotalTime
            // 
            lblTotalTime.AutoSize = true;
            lblTotalTime.Location = new System.Drawing.Point(868, 0);
            lblTotalTime.Name = "lblTotalTime";
            lblTotalTime.Size = new System.Drawing.Size(35, 17);
            lblTotalTime.TabIndex = 1;
            lblTotalTime.Text = "00:00";
            // 
            // VideoPlayer
            // 
            ClientSize = new System.Drawing.Size(1248, 500);
            Controls.Add(splitContainerMain);
            Name = "VideoPlayer";
            Text = "视频播放器";
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)videoView).EndInit();
            flowButtons.ResumeLayout(false);
            flowButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackVolume).EndInit();
            pnlProgress.ResumeLayout(false);
            tbl.ResumeLayout(false);
            tbl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackProgress).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tbl;
    }
}
