using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SimpleFileExplorer
{
    public static class ThemeManager
    {
        // 订阅系统主题变化以便在选择 System 模式时自动同步
        static ThemeManager()
        {
            try
            {
                Microsoft.Win32.SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
            }
            catch { }
        }

        private static void OnUserPreferenceChanged(object sender, Microsoft.Win32.UserPreferenceChangedEventArgs e)
        {
            // 仅在应用设置为跟随系统时响应
            if (_currentTheme == AppTheme.System)
            {
                try
                {
                    ApplyThemeToAllOpenForms(GetSystemTheme());
                }
                catch { }
            }
        }

        public enum AppTheme
        {
            System,
            Light,
            Dark
        }

        private static AppTheme _currentTheme = AppTheme.Light;

        public static AppTheme CurrentTheme => _currentTheme;

        // 深色主题颜色
        private static Color DarkBackColor = Color.FromArgb(30, 30, 30);
        private static Color DarkForeColor = Color.FromArgb(220, 220, 220);
        private static Color DarkControlBack = Color.FromArgb(45, 45, 48);
        private static Color DarkControlFore = Color.FromArgb(220, 220, 220);
        private static Color DarkMenuBack = Color.FromArgb(45, 45, 48);
        private static Color DarkMenuFore = Color.FromArgb(220, 220, 220);
        private static Color DarkHighlight = Color.FromArgb(0, 122, 204);
        private static Color DarkBorder = Color.FromArgb(60, 60, 60);

        // 浅色主题颜色（系统默认）
        private static Color LightBackColor = SystemColors.Window;
        private static Color LightForeColor = SystemColors.WindowText;
        private static Color LightControlBack = SystemColors.Control;
        private static Color LightControlFore = SystemColors.ControlText;
        private static Color LightMenuBack = SystemColors.Menu;
        private static Color LightMenuFore = SystemColors.MenuText;
        private static Color LightHighlight = SystemColors.Highlight;
        private static Color LightBorder = SystemColors.ControlDark;

        public static AppTheme GetSystemTheme()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        object value = key.GetValue("AppsUseLightTheme");
                        if (value != null && value is int)
                        {
                            int useLight = (int)value;
                            return useLight == 0 ? AppTheme.Dark : AppTheme.Light;
                        }
                    }
                }
            }
            catch { }
            return AppTheme.Light; // 默认为浅色
        }

        public static AppTheme GetEffectiveTheme(AppTheme setting)
        {
            if (setting == AppTheme.System)
                return GetSystemTheme();
            return setting;
        }

        public static void SetTheme(AppTheme setting)
        {
            _currentTheme = setting;
            AppTheme effective = GetEffectiveTheme(setting);
            ApplyThemeToAllOpenForms(effective);
        }

        private static void ApplyThemeToAllOpenForms(AppTheme effectiveTheme)
        {
            bool isDark = (effectiveTheme == AppTheme.Dark);
            foreach (Form form in Application.OpenForms)
            {
                ApplyThemeToControl(form, isDark);
                ApplyThemeToMenu(form, isDark);
            }
        }

        public static void ApplyThemeToControl(Control control, bool isDark)
        {
            // 只修改颜色，不修改位置/大小/Dock
            // 对于顶层窗体使用更深的背景色以便有层次感
            if (control is Form form)
            {
                form.BackColor = isDark ? DarkBackColor : LightBackColor;
                form.ForeColor = isDark ? DarkForeColor : LightForeColor;
            }
            else if (isDark)
            {
                control.BackColor = DarkControlBack;
                control.ForeColor = DarkControlFore;
            }
            else
            {
                // 恢复系统颜色，但不包括可能被手动设置的控件（如 ListView 等我们用特殊处理）
                // 需要区分不同类型的控件
            }

            // 特殊处理按类型
            if (control is ListView listView)
            {
                listView.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                listView.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
            }
            else if (control is TreeView treeView)
            {
                treeView.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                treeView.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                textBox.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
            }
            else if (control is RichTextBox richTextBox)
            {
                richTextBox.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                richTextBox.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                comboBox.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
            }
            else if (control is ListBox listBox)
            {
                listBox.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                listBox.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
            }
            else if (control is Button button)
            {
                button.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                button.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
                // 不修改 FlatStyle，以免影响布局
            }
            else if (control is Label label)
            {
                label.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                label.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
            }
            else if (control is Panel panel)
            {
                panel.BackColor = isDark ? DarkControlBack : SystemColors.Control;
            }
            else if (control is StatusStrip statusStrip)
            {
                statusStrip.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                statusStrip.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
                foreach (ToolStripItem item in statusStrip.Items)
                {
                    item.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                    item.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
                }
            }
            else if (control is ToolStrip toolStrip)
            {
                toolStrip.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                toolStrip.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
                // 使用自定义 Renderer 改善下拉菜单及选中项的颜色
                try
                {
                    toolStrip.Renderer = new ToolStripProfessionalRenderer(new CustomProfessionalColorTable(isDark));
                }
                catch { }
                ApplyThemeToToolStripItems(toolStrip.Items, isDark);
            }
            else if (control is ContextMenuStrip contextMenu)
            {
                contextMenu.BackColor = isDark ? DarkMenuBack : SystemColors.Menu;
                contextMenu.ForeColor = isDark ? DarkMenuFore : SystemColors.MenuText;
                try
                {
                    contextMenu.Renderer = new ToolStripProfessionalRenderer(new CustomProfessionalColorTable(isDark));
                }
                catch { }
                ApplyThemeToToolStripItems(contextMenu.Items, isDark);
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = isDark ? DarkBackColor : SystemColors.Window;
                dgv.DefaultCellStyle.BackColor = isDark ? DarkBackColor : SystemColors.Window;
                dgv.DefaultCellStyle.ForeColor = isDark ? DarkForeColor : SystemColors.WindowText;
                dgv.DefaultCellStyle.SelectionBackColor = isDark ? DarkHighlight : SystemColors.Highlight;
                dgv.DefaultCellStyle.SelectionForeColor = isDark ? DarkForeColor : SystemColors.HighlightText;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
                dgv.RowHeadersDefaultCellStyle.BackColor = isDark ? DarkControlBack : SystemColors.Control;
                dgv.RowHeadersDefaultCellStyle.ForeColor = isDark ? DarkControlFore : SystemColors.ControlText;
                dgv.GridColor = isDark ? DarkBorder : SystemColors.ControlDark;
            }
            else
            {
                // 其他控件尝试设置默认颜色，但不覆盖布局属性
                if (isDark)
                {
                    control.BackColor = DarkControlBack;
                    control.ForeColor = DarkControlFore;
                }
                else
                {
                    control.BackColor = SystemColors.Control;
                    control.ForeColor = SystemColors.ControlText;
                }
            }

            // 递归处理子控件，但跳过容器控件的布局相关属性
            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child, isDark);
            }
        }

        private static void ApplyThemeToToolStripItems(ToolStripItemCollection items, bool isDark)
        {
            foreach (ToolStripItem item in items)
            {
                try
                {
                    item.BackColor = isDark ? DarkMenuBack : LightMenuBack;
                    item.ForeColor = isDark ? DarkMenuFore : LightMenuFore;
                }
                catch { }

                if (item is ToolStripMenuItem menuItem && menuItem.DropDownItems.Count > 0)
                {
                    ApplyThemeToToolStripItems(menuItem.DropDownItems, isDark);
                }
            }
        }

        private class CustomProfessionalColorTable : ProfessionalColorTable
        {
            private readonly bool _isDark;
            public CustomProfessionalColorTable(bool isDark)
            {
                _isDark = isDark;
            }

            public override Color MenuItemSelected => _isDark ? DarkHighlight : base.MenuItemSelected;
            public override Color MenuItemSelectedGradientBegin => _isDark ? DarkHighlight : base.MenuItemSelectedGradientBegin;
            public override Color MenuItemSelectedGradientEnd => _isDark ? DarkMenuBack : base.MenuItemSelectedGradientEnd;
            public override Color ToolStripDropDownBackground => _isDark ? DarkMenuBack : base.ToolStripDropDownBackground;
            public override Color ImageMarginGradientBegin => _isDark ? DarkMenuBack : base.ImageMarginGradientBegin;
            public override Color ImageMarginGradientEnd => _isDark ? DarkMenuBack : base.ImageMarginGradientEnd;
            public override Color MenuItemBorder => _isDark ? DarkBorder : base.MenuItemBorder;
            public override Color ToolStripBorder => _isDark ? DarkBorder : base.ToolStripBorder;
        }

        private static void ApplyThemeToMenu(Form form, bool isDark)
        {
            // 处理 MainMenuStrip 和 MenuStrip
            if (form.MainMenuStrip != null)
                ApplyThemeToControl(form.MainMenuStrip, isDark);
            foreach (Control ctrl in form.Controls)
            {
                if (ctrl is MenuStrip menuStrip)
                {
                    ApplyThemeToControl(menuStrip, isDark);
                }
                else if (ctrl is ContextMenuStrip contextMenu)
                {
                    ApplyThemeToControl(contextMenu, isDark);
                }
            }
        }

        public static AppTheme GetThemeFromConfig()
        {
            string configFile = "UserSettings.json";
            try
            {
                if (System.IO.File.Exists(configFile))
                {
                    string json = System.IO.File.ReadAllText(configFile);
                    var config = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config != null && config.ContainsKey("Theme"))
                    {
                        if (config["Theme"] == "Dark") return AppTheme.Dark;
                        else if (config["Theme"] == "System") return AppTheme.System;
                    }
                }
            }
            catch { }
            return AppTheme.Light;
        }
    }
}
