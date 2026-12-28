using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SimpleFileExplorer
{
    public partial class SettingsForm : Form
    {
        private const string ConfigFile = "UserSettings.json";

        public SettingsForm()
        {
            InitializeComponent();
            LoadConfig();
            ApplyLanguage();
            // 应用当前主题（调用重载方法，传入当前主题状态）
            ThemeManager.ApplyThemeToControl(this, ThemeManager.CurrentTheme == ThemeManager.AppTheme.Dark);
        }

        private void LoadConfig()
        {
            var config = new Dictionary<string, string>();
            try
            {
                if (File.Exists(ConfigFile))
                {
                    string json = File.ReadAllText(ConfigFile);
                    config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config == null) config = new Dictionary<string, string>();
                }
            }
            catch { config = new Dictionary<string, string>(); }

            if (config.ContainsKey("Language"))
                radioEnglish.Checked = (config["Language"] == "en-US");
            else
                radioChinese.Checked = true;

            if (config.ContainsKey("ViewMode"))
            {
                string view = config["ViewMode"];
                int index = 0;
                switch (view)
                {
                    case "Details": index = 0; break;
                    case "LargeIcon": index = 1; break;
                    case "SmallIcon": index = 2; break;
                    case "List": index = 3; break;
                    case "Tile": index = 4; break;
                }
                comboViewMode.SelectedIndex = index;
            }
            else
                comboViewMode.SelectedIndex = 0;

            if (config.ContainsKey("Theme"))
            {
                string theme = config["Theme"];
                if (theme == "Dark") comboTheme.SelectedIndex = 2;
                else if (theme == "System") comboTheme.SelectedIndex = 0;
                else comboTheme.SelectedIndex = 1;
            }
            else
                comboTheme.SelectedIndex = 1;
        }

        private void SaveConfig()
        {
            string lang = radioEnglish.Checked ? "en-US" : "zh-CN";
            string[] viewModes = { "Details", "LargeIcon", "SmallIcon", "List", "Tile" };
            string view = viewModes[comboViewMode.SelectedIndex];
            string[] themeNames = { "System", "Light", "Dark" };
            string theme = themeNames[comboTheme.SelectedIndex];

            var config = new Dictionary<string, string>
            {
                { "Language", lang },
                { "ViewMode", view },
                { "Theme", theme }
            };
            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigFile, json);
        }

        private void ApplyLanguage()
        {
            bool en = radioEnglish.Checked;
            this.Text = en ? "Settings" : "设置";
            labelLanguage.Text = en ? "Language:" : "选择语言：";
            labelView.Text = en ? "View Mode:" : "视图模式：";
            labelTheme.Text = en ? "Theme:" : "主题：";
            btnOK.Text = en ? "OK" : "确定";
            btnCancel.Text = en ? "Cancel" : "取消";

            int selectedIndex = comboViewMode.SelectedIndex;
            comboViewMode.Items.Clear();
            if (en)
            {
                comboViewMode.Items.Add("Details");
                comboViewMode.Items.Add("Large Icons");
                comboViewMode.Items.Add("Small Icons");
                comboViewMode.Items.Add("List");
                comboViewMode.Items.Add("Tile");
            }
            else
            {
                comboViewMode.Items.Add("详细信息");
                comboViewMode.Items.Add("大图标");
                comboViewMode.Items.Add("小图标");
                comboViewMode.Items.Add("列表");
                comboViewMode.Items.Add("平铺");
            }
            if (selectedIndex >= 0 && selectedIndex < comboViewMode.Items.Count)
                comboViewMode.SelectedIndex = selectedIndex;
            else
                comboViewMode.SelectedIndex = 0;

            int themeIndex = comboTheme.SelectedIndex;
            comboTheme.Items.Clear();
            if (en)
            {
                comboTheme.Items.Add("System");
                comboTheme.Items.Add("Light");
                comboTheme.Items.Add("Dark");
            }
            else
            {
                comboTheme.Items.Add("系统");
                comboTheme.Items.Add("浅色");
                comboTheme.Items.Add("深色");
            }
            if (themeIndex >= 0 && themeIndex < comboTheme.Items.Count)
                comboTheme.SelectedIndex = themeIndex;
            else
                comboTheme.SelectedIndex = 1;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveConfig();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
