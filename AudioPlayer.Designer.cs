namespace SimpleFileExplorer
{
    partial class AudioPlayer
    {
        private System.ComponentModel.IContainer components = null;

        // 所有控件声明
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.ListBox listBoxPlaylist;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblNowPlaying;
        private System.Windows.Forms.TrackBar trackProgress;
        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.Label lblTotalTime;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trackVolume;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            splitContainerMain = new System.Windows.Forms.SplitContainer();
            listBoxPlaylist = new System.Windows.Forms.ListBox();
            panelRight = new System.Windows.Forms.Panel();
            lblNowPlaying = new System.Windows.Forms.Label();
            trackProgress = new System.Windows.Forms.TrackBar();
            lblCurrentTime = new System.Windows.Forms.Label();
            lblTotalTime = new System.Windows.Forms.Label();
            btnPrev = new System.Windows.Forms.Button();
            btnPlay = new System.Windows.Forms.Button();
            btnPause = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            btnNext = new System.Windows.Forms.Button();
            lblVolume = new System.Windows.Forms.Label();
            trackVolume = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackProgress).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackVolume).BeginInit();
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
            splitContainerMain.Size = new System.Drawing.Size(700, 430);
            splitContainerMain.SplitterDistance = 180;
            splitContainerMain.TabIndex = 0;
            // 
            // listBoxPlaylist
            // 
            listBoxPlaylist.Dock = System.Windows.Forms.DockStyle.Fill;
            listBoxPlaylist.FormattingEnabled = true;
            listBoxPlaylist.Location = new System.Drawing.Point(0, 0);
            listBoxPlaylist.Name = "listBoxPlaylist";
            listBoxPlaylist.Size = new System.Drawing.Size(180, 430);
            listBoxPlaylist.TabIndex = 0;
            listBoxPlaylist.DoubleClick += ListBoxPlaylist_DoubleClick;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(lblNowPlaying);
            panelRight.Controls.Add(trackProgress);
            panelRight.Controls.Add(lblCurrentTime);
            panelRight.Controls.Add(lblTotalTime);
            panelRight.Controls.Add(btnPrev);
            panelRight.Controls.Add(btnPlay);
            panelRight.Controls.Add(btnPause);
            panelRight.Controls.Add(btnStop);
            panelRight.Controls.Add(btnNext);
            panelRight.Controls.Add(lblVolume);
            panelRight.Controls.Add(trackVolume);
            panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            panelRight.Location = new System.Drawing.Point(0, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new System.Drawing.Size(516, 430);
            panelRight.TabIndex = 0;
            // 
            // lblNowPlaying
            // 
            lblNowPlaying.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblNowPlaying.Font = new System.Drawing.Font("微软雅黑", 10F);
            lblNowPlaying.Location = new System.Drawing.Point(20, 80);
            lblNowPlaying.Name = "lblNowPlaying";
            lblNowPlaying.Size = new System.Drawing.Size(470, 30);
            lblNowPlaying.TabIndex = 0;
            lblNowPlaying.Text = "未播放";
            lblNowPlaying.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblNowPlaying.Click += lblNowPlaying_Click;
            // 
            // trackProgress
            // 
            trackProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            trackProgress.Location = new System.Drawing.Point(20, 120);
            trackProgress.Name = "trackProgress";
            trackProgress.Size = new System.Drawing.Size(470, 45);
            trackProgress.TabIndex = 1;
            trackProgress.TickFrequency = 10;
            trackProgress.Scroll += TrackProgress_Scroll;
            // 
            // lblCurrentTime
            // 
            lblCurrentTime.Location = new System.Drawing.Point(20, 168);
            lblCurrentTime.Name = "lblCurrentTime";
            lblCurrentTime.Size = new System.Drawing.Size(60, 20);
            lblCurrentTime.TabIndex = 2;
            lblCurrentTime.Text = "00:00";
            lblCurrentTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalTime
            // 
            lblTotalTime.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblTotalTime.Location = new System.Drawing.Point(430, 168);
            lblTotalTime.Name = "lblTotalTime";
            lblTotalTime.Size = new System.Drawing.Size(60, 20);
            lblTotalTime.TabIndex = 3;
            lblTotalTime.Text = "00:00";
            lblTotalTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnPrev
            // 
            btnPrev.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnPrev.Location = new System.Drawing.Point(84, 204);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new System.Drawing.Size(60, 40);
            btnPrev.TabIndex = 4;
            btnPrev.Text = "⏮";
            btnPrev.Click += BtnPrev_Click;
            // 
            // btnPlay
            // 
            btnPlay.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            btnPlay.Location = new System.Drawing.Point(154, 204);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new System.Drawing.Size(60, 40);
            btnPlay.TabIndex = 5;
            btnPlay.Text = "▶";
            btnPlay.Click += BtnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new System.Drawing.Point(224, 204);
            btnPause.Name = "btnPause";
            btnPause.Size = new System.Drawing.Size(60, 40);
            btnPause.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            btnPause.TabIndex = 6;
            btnPause.Text = "⏸";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += BtnPause_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new System.Drawing.Point(294, 204);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(60, 40);
            btnStop.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            btnStop.TabIndex = 7;
            btnStop.Text = "⏹";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += BtnStop_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new System.Drawing.Point(364, 204);
            btnNext.Name = "btnNext";
            btnNext.Size = new System.Drawing.Size(60, 40);
            btnNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnNext.TabIndex = 8;
            btnNext.Text = "⏭";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += BtnNext_Click;
            // 
            // lblVolume
            // 
            lblVolume.Location = new System.Drawing.Point(20, 278);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new System.Drawing.Size(40, 20);
            lblVolume.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblVolume.TabIndex = 9;
            lblVolume.Text = "音量";
            lblVolume.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trackVolume
            // 
            trackVolume.Location = new System.Drawing.Point(65, 278);
            trackVolume.Maximum = 100;
            trackVolume.Name = "trackVolume";
            trackVolume.Size = new System.Drawing.Size(425, 45);
            trackVolume.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            trackVolume.TabIndex = 10;
            trackVolume.TickFrequency = 10;
            trackVolume.Value = 80;
            trackVolume.Scroll += TrackVolume_Scroll;
            // 
            // AudioPlayer
            // 
            ClientSize = new System.Drawing.Size(700, 430);
            Controls.Add(splitContainerMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "AudioPlayer";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "音乐播放器";
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackProgress).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackVolume).EndInit();
            ResumeLayout(false);
        }
    }
}
