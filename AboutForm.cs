using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SimpleFileExplorer
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            LoadLanguage();

            ThemeManager.ApplyThemeToControl(this, ThemeManager.GetEffectiveTheme(ThemeManager.CurrentTheme) == ThemeManager.AppTheme.Dark);
        }

        private void LoadLanguage()
        {
            bool en = GetCurrentLanguage() == "en-US";
            this.Text = en ? "About" : "关于";
            lblTitle.Text = en ? "Simple File Explorer" : "精简文件资源管理器";
            lblDeveloper.Text = en ? "Developer: xX-NoNameLeft-Xx" : "开发者: xX-NoNameLeft-Xx";
            btnOK.Text = en ? "OK" : "确定";
            linkGitHub.Text = en ? "GitHub Repository" : "GitHub 仓库";
            lblWarning.Text = en
        ? "Note: This version is a subsequent revision based on the original work by neo-bit-233."
        : "注意：此版本是基于 neo-bit-233 原始工作的后续修订版。";
            lblVersion.Text = en ? "Ver:1.0.5" : "版本：1.0.5";

        }

        private string GetCurrentLanguage()
        {
            string configFile = "UserSettings.json";
            try
            {
                if (System.IO.File.Exists(configFile))
                {
                    string json = System.IO.File.ReadAllText(configFile);
                    var config = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config != null && config.ContainsKey("Language"))
                        return config["Language"];
                }
            }
            catch { }
            return "zh-CN";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkGitHub_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://github.com/neo-bit-233/Simple-File-Explorer",
                    UseShellExecute = true
                });
            }
            catch { }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        public static class MoreStarPls
        {
            public static string GetMessage() => "Thank you for the star! 🌟";
        }
    }
}
