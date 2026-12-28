namespace SimpleFileExplorer
{
    partial class OpenWithDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxPrograms;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnRemove;  // 新增：移除按钮
        private System.Windows.Forms.CheckBox checkBoxAlwaysUse;
        private System.Windows.Forms.Label labelInstruction;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            listBoxPrograms = new System.Windows.Forms.ListBox();
            btnOK = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            btnBrowse = new System.Windows.Forms.Button();
            btnRemove = new System.Windows.Forms.Button();
            checkBoxAlwaysUse = new System.Windows.Forms.CheckBox();
            labelInstruction = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // listBoxPrograms
            // 
            listBoxPrograms.FormattingEnabled = true;
            listBoxPrograms.Location = new System.Drawing.Point(14, 50);
            listBoxPrograms.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            listBoxPrograms.Name = "listBoxPrograms";
            listBoxPrograms.Size = new System.Drawing.Size(466, 276);
            listBoxPrograms.TabIndex = 0;
            // 
            // btnOK
            // 
            btnOK.Location = new System.Drawing.Point(288, 388);
            btnOK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(93, 30);
            btnOK.TabIndex = 1;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(389, 388);
            btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(93, 30);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new System.Drawing.Point(14, 334);
            btnBrowse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new System.Drawing.Size(93, 30);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new System.Drawing.Point(115, 334);
            btnRemove.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new System.Drawing.Size(93, 30);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // checkBoxAlwaysUse
            // 
            checkBoxAlwaysUse.AutoSize = true;
            checkBoxAlwaysUse.Location = new System.Drawing.Point(324, 340);
            checkBoxAlwaysUse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            checkBoxAlwaysUse.Name = "checkBoxAlwaysUse";
            checkBoxAlwaysUse.Size = new System.Drawing.Size(156, 21);
            checkBoxAlwaysUse.TabIndex = 5;
            checkBoxAlwaysUse.Text = "Always use this program";
            checkBoxAlwaysUse.UseVisualStyleBackColor = true;
            // 
            // labelInstruction
            // 
            labelInstruction.AutoSize = true;
            labelInstruction.Location = new System.Drawing.Point(14, 21);
            labelInstruction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelInstruction.Name = "labelInstruction";
            labelInstruction.Size = new System.Drawing.Size(283, 17);
            labelInstruction.TabIndex = 6;
            labelInstruction.Text = "Choose the program you want to open this file with:";
            // 
            // OpenWithDialog
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(495, 431);
            Controls.Add(labelInstruction);
            Controls.Add(checkBoxAlwaysUse);
            Controls.Add(btnRemove);
            Controls.Add(btnBrowse);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(listBoxPrograms);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OpenWithDialog";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Open with";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
