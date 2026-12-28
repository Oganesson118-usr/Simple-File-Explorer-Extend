namespace SimpleFileExplorer
{
    partial class AboutForm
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
            lblTitle = new System.Windows.Forms.Label();
            lblVersion = new System.Windows.Forms.Label();
            lblDeveloper = new System.Windows.Forms.Label();
            linkGitHub = new System.Windows.Forms.LinkLabel();
            btnOK = new System.Windows.Forms.Button();
            lblWarning = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("等线", 20F);
            lblTitle.Location = new System.Drawing.Point(35, 30);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(350, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "精简文件资源管理器";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVersion
            // 
            lblVersion.Location = new System.Drawing.Point(35, 85);
            lblVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new System.Drawing.Size(350, 26);
            lblVersion.TabIndex = 1;
            lblVersion.Text = "版本: 1.0.5";
            // 
            // lblDeveloper
            // 
            lblDeveloper.Location = new System.Drawing.Point(35, 137);
            lblDeveloper.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblDeveloper.Name = "lblDeveloper";
            lblDeveloper.Size = new System.Drawing.Size(350, 37);
            lblDeveloper.TabIndex = 2;
            lblDeveloper.Text = "原作者: neo-bit-233\r\n开发者: Oganesson118-usr";
            // 
            // linkGitHub
            // 
            linkGitHub.LinkColor = System.Drawing.Color.DodgerBlue;
            linkGitHub.Location = new System.Drawing.Point(35, 183);
            linkGitHub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            linkGitHub.Name = "linkGitHub";
            linkGitHub.Size = new System.Drawing.Size(350, 20);
            linkGitHub.TabIndex = 3;
            linkGitHub.TabStop = true;
            linkGitHub.Text = "原 GitHub 仓库";
            linkGitHub.LinkClicked += linkGitHub_LinkClicked;
            // 
            // btnOK
            // 
            btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnOK.Location = new System.Drawing.Point(314, 239);
            btnOK.Margin = new System.Windows.Forms.Padding(4);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(93, 30);
            btnOK.TabIndex = 4;
            btnOK.Text = "确定";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // lblWarning
            // 
            lblWarning.ForeColor = System.Drawing.Color.Red;
            lblWarning.Location = new System.Drawing.Point(35, 111);
            lblWarning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new System.Drawing.Size(350, 26);
            lblWarning.TabIndex = 5;
            lblWarning.Text = "注意：此版本为基于原作者neo-bit-233制作的后续版本";
            lblWarning.Click += label1_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 284);
            Controls.Add(lblWarning);
            Controls.Add(btnOK);
            Controls.Add(linkGitHub);
            Controls.Add(lblDeveloper);
            Controls.Add(lblVersion);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "关于";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblDeveloper;
        private System.Windows.Forms.LinkLabel linkGitHub;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblWarning;
    }
}
