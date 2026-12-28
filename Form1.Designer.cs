namespace SimpleFileExplorer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainerHorizontal;
        private System.Windows.Forms.SplitContainer splitContainerVertical;
        private System.Windows.Forms.TextBox textPath;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnForward;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.ImageList treeImageList;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripProgressBar statusProgressBar;
        private System.Windows.Forms.ToolStripStatusLabel statusCountLabel;
        private System.Windows.Forms.ContextMenuStrip contextMenuListView;
        private System.Windows.Forms.ToolStripMenuItem menuItemOpen;
        private System.Windows.Forms.ToolStripMenuItem menuItemOpenWith;
        private System.Windows.Forms.ToolStripSeparator menuSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuItemCut;
        private System.Windows.Forms.ToolStripMenuItem menuItemCopy;
        private System.Windows.Forms.ToolStripMenuItem menuItemPaste;
        private System.Windows.Forms.ToolStripMenuItem menuItemDelete;
        private System.Windows.Forms.ToolStripSeparator menuSeparator2;
        private System.Windows.Forms.ToolStripMenuItem menuItemNewFolder;
        private System.Windows.Forms.ToolStripMenuItem menuItemNewFile;
        private System.Windows.Forms.ToolStripSeparator menuSeparator3;
        private System.Windows.Forms.ToolStripMenuItem menuItemRename;
        private System.Windows.Forms.ToolStripMenuItem menuItemProperties;
        private System.Windows.Forms.ToolStripMenuItem menuItemAddToFavorites;
        private System.Windows.Forms.ToolStripMenuItem menuItemRemoveFromFavorites;
        private System.Windows.Forms.ToolStripMenuItem helpMenu;
        private System.Windows.Forms.ToolStripMenuItem aboutMenuItem;
        // 彩蛋标签（只保留这一个声明）
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            treeImageList = new System.Windows.Forms.ImageList(components);
            splitContainerHorizontal = new System.Windows.Forms.SplitContainer();
            label1 = new System.Windows.Forms.Label();
            panelToolbar = new System.Windows.Forms.Panel();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            tsbSettings = new System.Windows.Forms.ToolStripButton();
            helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            aboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            btnBack = new System.Windows.Forms.Button();
            btnForward = new System.Windows.Forms.Button();
            btnUp = new System.Windows.Forms.Button();
            textPath = new System.Windows.Forms.TextBox();
            btnStop = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            splitContainerVertical = new System.Windows.Forms.SplitContainer();
            treeView1 = new System.Windows.Forms.TreeView();
            listView1 = new System.Windows.Forms.ListView();
            statusStrip = new System.Windows.Forms.StatusStrip();
            statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            statusProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            statusCountLabel = new System.Windows.Forms.ToolStripStatusLabel();
            contextMenuListView = new System.Windows.Forms.ContextMenuStrip(components);
            menuItemOpen = new System.Windows.Forms.ToolStripMenuItem();
            menuItemOpenWith = new System.Windows.Forms.ToolStripMenuItem();
            menuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            menuItemCut = new System.Windows.Forms.ToolStripMenuItem();
            menuItemCopy = new System.Windows.Forms.ToolStripMenuItem();
            menuItemPaste = new System.Windows.Forms.ToolStripMenuItem();
            menuItemDelete = new System.Windows.Forms.ToolStripMenuItem();
            menuSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            menuItemNewFolder = new System.Windows.Forms.ToolStripMenuItem();
            menuItemNewFile = new System.Windows.Forms.ToolStripMenuItem();
            menuSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            menuItemRename = new System.Windows.Forms.ToolStripMenuItem();
            menuItemProperties = new System.Windows.Forms.ToolStripMenuItem();
            menuItemRemoveFromFavorites = new System.Windows.Forms.ToolStripMenuItem();
            menuItemAddToFavorites = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)splitContainerHorizontal).BeginInit();
            splitContainerHorizontal.Panel1.SuspendLayout();
            splitContainerHorizontal.Panel2.SuspendLayout();
            splitContainerHorizontal.SuspendLayout();
            panelToolbar.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerVertical).BeginInit();
            splitContainerVertical.Panel1.SuspendLayout();
            splitContainerVertical.Panel2.SuspendLayout();
            splitContainerVertical.SuspendLayout();
            statusStrip.SuspendLayout();
            contextMenuListView.SuspendLayout();
            SuspendLayout();
            // 
            // treeImageList
            // 
            treeImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            treeImageList.ImageSize = new System.Drawing.Size(16, 16);
            treeImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // splitContainerHorizontal
            // 
            splitContainerHorizontal.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainerHorizontal.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainerHorizontal.Location = new System.Drawing.Point(0, 0);
            splitContainerHorizontal.Margin = new System.Windows.Forms.Padding(4);
            splitContainerHorizontal.Name = "splitContainerHorizontal";
            splitContainerHorizontal.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerHorizontal.Panel1
            // 
            splitContainerHorizontal.Panel1.Controls.Add(label1);
            splitContainerHorizontal.Panel1.Controls.Add(panelToolbar);
            // 
            // splitContainerHorizontal.Panel2
            // 
            splitContainerHorizontal.Panel2.Controls.Add(splitContainerVertical);
            splitContainerHorizontal.Size = new System.Drawing.Size(917, 418);
            splitContainerHorizontal.SplitterDistance = 54;
            splitContainerHorizontal.SplitterWidth = 7;
            splitContainerHorizontal.TabIndex = 0;
            splitContainerHorizontal.SplitterMoved += splitContainerHorizontal_SplitterMoved_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(262, 194);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(379, 68);
            label1.TabIndex = 1;
            label1.Text = "Zvokco poov pboo dy eco drsc kzzvsmkdsyx dy iyeb rokbd'c myxdoxd!\r\n10←\r\nthx for using my application!\r\nalso, if you like this, give us a star pls!!";
            label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panelToolbar
            // 
            panelToolbar.Controls.Add(toolStrip1);
            panelToolbar.Controls.Add(btnBack);
            panelToolbar.Controls.Add(btnForward);
            panelToolbar.Controls.Add(btnUp);
            panelToolbar.Controls.Add(textPath);
            panelToolbar.Controls.Add(btnStop);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            panelToolbar.Location = new System.Drawing.Point(0, 0);
            panelToolbar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            panelToolbar.Name = "panelToolbar";
            panelToolbar.Padding = new System.Windows.Forms.Padding(6, 7, 6, 7);
            panelToolbar.Size = new System.Drawing.Size(917, 78);
            panelToolbar.TabIndex = 0;
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsbSettings, helpMenu });
            toolStrip1.Location = new System.Drawing.Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            toolStrip1.Size = new System.Drawing.Size(2000, 27);
            toolStrip1.TabIndex = 5;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbSettings
            // 
            tsbSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            tsbSettings.Name = "tsbSettings";
            tsbSettings.Size = new System.Drawing.Size(36, 24);
            tsbSettings.Text = "设置";
            // 
            // helpMenu
            // 
            helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { aboutMenuItem });
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new System.Drawing.Size(44, 27);
            helpMenu.Text = "帮助";
            // 
            // aboutMenuItem
            // 
            aboutMenuItem.Name = "aboutMenuItem";
            aboutMenuItem.Size = new System.Drawing.Size(100, 22);
            aboutMenuItem.Text = "关于";
            aboutMenuItem.Click += AboutMenuItem_Click;
            // 
            // btnBack
            // 
            btnBack.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnBack.Location = new System.Drawing.Point(-1, 28);
            btnBack.Margin = new System.Windows.Forms.Padding(4);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(46, 27);
            btnBack.TabIndex = 0;
            btnBack.Text = "←";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnForward
            // 
            btnForward.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnForward.Location = new System.Drawing.Point(44, 28);
            btnForward.Margin = new System.Windows.Forms.Padding(4);
            btnForward.Name = "btnForward";
            btnForward.Size = new System.Drawing.Size(46, 27);
            btnForward.TabIndex = 1;
            btnForward.Text = "→";
            btnForward.UseVisualStyleBackColor = true;
            // 
            // btnUp
            // 
            btnUp.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnUp.Location = new System.Drawing.Point(89, 28);
            btnUp.Margin = new System.Windows.Forms.Padding(4);
            btnUp.Name = "btnUp";
            btnUp.Size = new System.Drawing.Size(48, 27);
            btnUp.TabIndex = 2;
            btnUp.Text = "↑";
            btnUp.UseVisualStyleBackColor = true;
            // 
            // textPath
            // 
            textPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textPath.Cursor = System.Windows.Forms.Cursors.IBeam;
            textPath.Location = new System.Drawing.Point(137, 28);
            textPath.Margin = new System.Windows.Forms.Padding(4);
            textPath.Multiline = true;
            textPath.Name = "textPath";
            textPath.Size = new System.Drawing.Size(635, 26);
            textPath.TabIndex = 0;
            textPath.Text = "Path";
            // 
            // btnStop
            // 
            btnStop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnStop.Enabled = false;
            btnStop.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnStop.Location = new System.Drawing.Point(845, 28);
            btnStop.Margin = new System.Windows.Forms.Padding(4);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(71, 27);
            btnStop.TabIndex = 3;
            btnStop.Text = "停止";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click_1;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnRefresh.Location = new System.Drawing.Point(774, 28);
            btnRefresh.Margin = new System.Windows.Forms.Padding(4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(69, 27);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "刷新";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // splitContainerVertical
            // 
            splitContainerVertical.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainerVertical.Location = new System.Drawing.Point(0, 0);
            splitContainerVertical.Margin = new System.Windows.Forms.Padding(4);
            splitContainerVertical.Name = "splitContainerVertical";
            // 
            // splitContainerVertical.Panel1
            // 
            splitContainerVertical.Panel1.Controls.Add(treeView1);
            // 
            // splitContainerVertical.Panel2
            // 
            splitContainerVertical.Panel2.Controls.Add(listView1);
            splitContainerVertical.Size = new System.Drawing.Size(917, 357);
            splitContainerVertical.SplitterDistance = 199;
            splitContainerVertical.SplitterWidth = 6;
            splitContainerVertical.TabIndex = 1;
            // 
            // treeView1
            // 
            treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            treeView1.ImageIndex = 0;
            treeView1.AllowDrop = true;
            treeView1.ImageList = treeImageList;
            treeView1.Location = new System.Drawing.Point(0, 0);
            treeView1.Margin = new System.Windows.Forms.Padding(4);
            treeView1.Name = "treeView1";
            treeView1.SelectedImageIndex = 0;
            treeView1.Size = new System.Drawing.Size(199, 357);
            treeView1.TabIndex = 0;
            // 
            // listView1
            // 
            listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.Location = new System.Drawing.Point(0, 0);
            listView1.Margin = new System.Windows.Forms.Padding(4);
            listView1.Name = "listView1";
            listView1.Size = new System.Drawing.Size(712, 357);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = System.Windows.Forms.View.Details;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusLabel, statusProgressBar, statusCountLabel });
            statusStrip.Location = new System.Drawing.Point(0, 418);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            statusStrip.Size = new System.Drawing.Size(917, 22);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "statusStrip";
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(32, 17);
            statusLabel.Text = "就绪";
            // 
            // statusProgressBar
            // 
            statusProgressBar.AutoSize = false;
            statusProgressBar.Name = "statusProgressBar";
            statusProgressBar.Size = new System.Drawing.Size(175, 16);
            statusProgressBar.Visible = false;
            // 
            // statusCountLabel
            // 
            statusCountLabel.Name = "statusCountLabel";
            statusCountLabel.Size = new System.Drawing.Size(868, 17);
            statusCountLabel.Spring = true;
            statusCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // contextMenuListView
            // 
            contextMenuListView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { menuItemOpen, menuItemOpenWith, menuSeparator1, menuItemCut, menuItemCopy, menuItemPaste, menuItemDelete, menuSeparator2, menuItemNewFolder, menuItemNewFile, menuSeparator3, menuItemRename, menuItemAddToFavorites, menuItemRemoveFromFavorites, menuItemProperties });
            contextMenuListView.Name = "contextMenuListView";
            contextMenuListView.Size = new System.Drawing.Size(137, 242);
            // 
            // menuItemOpen
            // 
            menuItemOpen.Name = "menuItemOpen";
            menuItemOpen.Size = new System.Drawing.Size(136, 22);
            menuItemOpen.Text = "打开";
            // 
            // menuItemOpenWith
            // 
            menuItemOpenWith.Name = "menuItemOpenWith";
            menuItemOpenWith.Size = new System.Drawing.Size(136, 22);
            menuItemOpenWith.Text = "打开方式";
            // 
            // menuSeparator1
            // 
            menuSeparator1.Name = "menuSeparator1";
            menuSeparator1.Size = new System.Drawing.Size(133, 6);
            // 
            // menuItemCut
            // 
            menuItemCut.Name = "menuItemCut";
            menuItemCut.Size = new System.Drawing.Size(136, 22);
            menuItemCut.Text = "剪切";
            // 
            // menuItemCopy
            // 
            menuItemCopy.Name = "menuItemCopy";
            menuItemCopy.Size = new System.Drawing.Size(136, 22);
            menuItemCopy.Text = "复制";
            // 
            // menuItemPaste
            // 
            menuItemPaste.Name = "menuItemPaste";
            menuItemPaste.Size = new System.Drawing.Size(136, 22);
            menuItemPaste.Text = "粘贴";
            // 
            // menuItemDelete
            // 
            menuItemDelete.Name = "menuItemDelete";
            menuItemDelete.Size = new System.Drawing.Size(136, 22);
            menuItemDelete.Text = "删除";
            // 
            // menuSeparator2
            // 
            menuSeparator2.Name = "menuSeparator2";
            menuSeparator2.Size = new System.Drawing.Size(133, 6);
            // 
            // menuItemNewFolder
            // 
            menuItemNewFolder.Name = "menuItemNewFolder";
            menuItemNewFolder.Size = new System.Drawing.Size(136, 22);
            menuItemNewFolder.Text = "新建文件夹";
            // 
            // menuItemNewFile
            // 
            menuItemNewFile.Name = "menuItemNewFile";
            menuItemNewFile.Size = new System.Drawing.Size(136, 22);
            menuItemNewFile.Text = "新建文件";
            // 
            // menuSeparator3
            // 
            menuSeparator3.Name = "menuSeparator3";
            menuSeparator3.Size = new System.Drawing.Size(133, 6);
            // 
            // menuItemRename
            // 
            menuItemRename.Name = "menuItemRename";
            menuItemRename.Size = new System.Drawing.Size(136, 22);
            menuItemRename.Text = "重命名";
            // 
            // menuItemProperties
            // 
            menuItemProperties.Name = "menuItemProperties";
            menuItemProperties.Size = new System.Drawing.Size(136, 22);
            menuItemProperties.Text = "属性";
            // 
            // menuItemAddToFavorites
            // 
            menuItemAddToFavorites.Name = "menuItemAddToFavorites";
            menuItemAddToFavorites.Size = new System.Drawing.Size(136, 22);
            menuItemAddToFavorites.Text = "添加到收藏夹";
            menuItemAddToFavorites.Click += new System.EventHandler(this.MenuItemAddToFavorites_Click);
            // 
            // menuItemRemoveFromFavorites
            // 
            menuItemRemoveFromFavorites.Name = "menuItemRemoveFromFavorites";
            menuItemRemoveFromFavorites.Size = new System.Drawing.Size(136, 22);
            menuItemRemoveFromFavorites.Text = "移出收藏夹";
            menuItemRemoveFromFavorites.Click += new System.EventHandler(this.MenuItemRemoveFromFavorites_Click);
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(917, 440);
            Controls.Add(splitContainerHorizontal);
            Controls.Add(statusStrip);
            Margin = new System.Windows.Forms.Padding(4);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            splitContainerHorizontal.Panel1.ResumeLayout(false);
            splitContainerHorizontal.Panel1.PerformLayout();
            splitContainerHorizontal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerHorizontal).EndInit();
            splitContainerHorizontal.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            splitContainerVertical.Panel1.ResumeLayout(false);
            splitContainerVertical.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerVertical).EndInit();
            splitContainerVertical.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            contextMenuListView.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSettings;
    }
}