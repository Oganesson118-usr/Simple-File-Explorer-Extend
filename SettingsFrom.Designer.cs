namespace SimpleFileExplorer
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelLanguage;
        private System.Windows.Forms.RadioButton radioChinese;
        private System.Windows.Forms.RadioButton radioEnglish;
        private System.Windows.Forms.Label labelView;
        private System.Windows.Forms.ComboBox comboViewMode;
        private System.Windows.Forms.Label labelTheme;
        private System.Windows.Forms.ComboBox comboTheme;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelLanguage = new System.Windows.Forms.Label();
            radioChinese = new System.Windows.Forms.RadioButton();
            radioEnglish = new System.Windows.Forms.RadioButton();
            labelView = new System.Windows.Forms.Label();
            comboViewMode = new System.Windows.Forms.ComboBox();
            labelTheme = new System.Windows.Forms.Label();
            comboTheme = new System.Windows.Forms.ComboBox();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // labelLanguage
            // 
            labelLanguage.AutoSize = true;
            labelLanguage.Location = new System.Drawing.Point(23, 28);
            labelLanguage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelLanguage.Name = "labelLanguage";
            labelLanguage.Size = new System.Drawing.Size(68, 17);
            labelLanguage.TabIndex = 0;
            labelLanguage.Text = "选择语言：";
            // 
            // radioChinese
            // 
            radioChinese.AutoSize = true;
            radioChinese.Location = new System.Drawing.Point(35, 63);
            radioChinese.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            radioChinese.Name = "radioChinese";
            radioChinese.Size = new System.Drawing.Size(74, 21);
            radioChinese.TabIndex = 1;
            radioChinese.TabStop = true;
            radioChinese.Text = "简体中文";
            radioChinese.UseVisualStyleBackColor = true;
            // 
            // radioEnglish
            // 
            radioEnglish.AutoSize = true;
            radioEnglish.Location = new System.Drawing.Point(175, 63);
            radioEnglish.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            radioEnglish.Name = "radioEnglish";
            radioEnglish.Size = new System.Drawing.Size(64, 21);
            radioEnglish.TabIndex = 2;
            radioEnglish.TabStop = true;
            radioEnglish.Text = "English";
            radioEnglish.UseVisualStyleBackColor = true;
            // 
            // labelView
            // 
            labelView.AutoSize = true;
            labelView.Location = new System.Drawing.Point(23, 113);
            labelView.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelView.Name = "labelView";
            labelView.Size = new System.Drawing.Size(68, 17);
            labelView.TabIndex = 3;
            labelView.Text = "视图模式：";
            // 
            // comboViewMode
            // 
            comboViewMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboViewMode.Items.AddRange(new object[] { "详细信息", "大图标", "小图标", "列表", "平铺" });
            comboViewMode.Location = new System.Drawing.Point(35, 148);
            comboViewMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboViewMode.Name = "comboViewMode";
            comboViewMode.Size = new System.Drawing.Size(209, 25);
            comboViewMode.TabIndex = 4;
            // 
            // labelTheme
            // 
            labelTheme.AutoSize = true;
            labelTheme.Location = new System.Drawing.Point(23, 205);
            labelTheme.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelTheme.Name = "labelTheme";
            labelTheme.Size = new System.Drawing.Size(44, 17);
            labelTheme.TabIndex = 5;
            labelTheme.Text = "主题：";
            // 
            // comboTheme
            // 
            comboTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboTheme.Items.AddRange(new object[] { "系统", "浅色", "深色" });
            comboTheme.Location = new System.Drawing.Point(35, 240);
            comboTheme.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboTheme.Name = "comboTheme";
            comboTheme.Size = new System.Drawing.Size(209, 25);
            comboTheme.TabIndex = 6;
            // 
            // btnOK
            // 
            btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnOK.Location = new System.Drawing.Point(69, 320);
            btnOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(93, 30);
            btnOK.TabIndex = 7;
            btnOK.Text = "确定";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
            btnCancel.Location = new System.Drawing.Point(170, 320);
            btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(93, 30);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "取消";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(276, 364);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(comboTheme);
            Controls.Add(labelTheme);
            Controls.Add(comboViewMode);
            Controls.Add(labelView);
            Controls.Add(radioEnglish);
            Controls.Add(radioChinese);
            Controls.Add(labelLanguage);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "设置";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
