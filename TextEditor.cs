using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Text.Json;
using System.Collections.Generic;

namespace SimpleFileExplorer
{
    public partial class TextEditor : Form
    {
        private string currentFilePath;
        private bool isModified;

        public TextEditor(string filePath = null)
        {
            InitializeComponent();
            currentFilePath = filePath;
            _ = LoadFileAsync();
            ApplyLanguage();
            UpdateTitle();

            ThemeManager.ApplyThemeToControl(this, ThemeManager.GetEffectiveTheme(ThemeManager.CurrentTheme) == ThemeManager.AppTheme.Dark);
        }

        private string GetCurrentLanguage()
        {
            string configFile = "UserSettings.json";
            try
            {
                if (File.Exists(configFile))
                {
                    string json = File.ReadAllText(configFile);
                    var config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config != null && config.ContainsKey("Language"))
                        return config["Language"];
                }
            }
            catch { }
            return "zh-CN";
        }

        private bool IsEnglish() => GetCurrentLanguage() == "en-US";

        private void ApplyLanguage()
        {
            bool en = IsEnglish();
            btnSave.Text = en ? "Save" : "保存";
            btnSaveAs.Text = en ? "Save As" : "另存为";
            btnFont.Text = en ? "Font" : "字体";
            btnWordWrap.Text = richTextBox.WordWrap ? (en ? "Word Wrap (On)" : "自动换行 (开)") : (en ? "Word Wrap (Off)" : "自动换行 (关)");
        }

        private async Task LoadFileAsync()
        {
            if (!string.IsNullOrEmpty(currentFilePath) && File.Exists(currentFilePath))
            {
                try
                {
                    string content = await File.ReadAllTextAsync(currentFilePath);
                    richTextBox.Text = content;
                    isModified = false;
                }
                catch (Exception ex)
                {
                    string msg = IsEnglish() ? $"Cannot load file: {ex.Message}" : $"无法加载文件：{ex.Message}";
                    MessageBox.Show(msg, IsEnglish() ? "Error" : "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                richTextBox.Text = "";
                isModified = false;
            }
        }

        private void UpdateTitle()
        {
            string fileName = string.IsNullOrEmpty(currentFilePath) ? "Untitled" : Path.GetFileName(currentFilePath);
            string titlePrefix = IsEnglish() ? "Text Editor" : "文本编辑器";
            this.Text = $"{titlePrefix} - {(isModified ? "*" : "")}{fileName}";
        }

        private void richTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!isModified)
            {
                isModified = true;
                UpdateTitle();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveFileAsync();
        }

        private async void btnSaveAs_Click(object sender, EventArgs e)
        {
            await SaveFileAsAsync();
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();
            fd.Font = richTextBox.Font;
            if (fd.ShowDialog() == DialogResult.OK)
            {
                richTextBox.Font = fd.Font;
            }
        }

        private void btnWordWrap_Click(object sender, EventArgs e)
        {
            richTextBox.WordWrap = !richTextBox.WordWrap;
            bool en = IsEnglish();
            btnWordWrap.Text = richTextBox.WordWrap ? (en ? "Word Wrap (On)" : "自动换行 (开)") : (en ? "Word Wrap (Off)" : "自动换行 (关)");
        }

        private async Task SaveFileAsync()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                await SaveFileAsAsync();
                return;
            }

            try
            {
                await File.WriteAllTextAsync(currentFilePath, richTextBox.Text);
                isModified = false;
                UpdateTitle();
                MessageBox.Show(IsEnglish() ? "Saved successfully" : "保存成功", IsEnglish() ? "Information" : "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(IsEnglish() ? $"Save failed: {ex.Message}" : $"保存失败：{ex.Message}", IsEnglish() ? "Error" : "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveFileAsAsync()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = IsEnglish() ? "Text files (*.txt)|*.txt|All files (*.*)|*.*" : "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
            sfd.DefaultExt = "txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = sfd.FileName;
                await SaveFileAsync();
            }
        }

        private void TextEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isModified)
            {
                string msg = IsEnglish() ? "The file has been modified. Do you want to save?" : "文件已修改，是否保存？";
                string title = IsEnglish() ? "Information" : "提示";
                var result = MessageBox.Show(msg, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                    SaveFileAsync().GetAwaiter().GetResult();
                else if (result == DialogResult.Cancel)
                    e.Cancel = true;
            }
        }
    }
}
