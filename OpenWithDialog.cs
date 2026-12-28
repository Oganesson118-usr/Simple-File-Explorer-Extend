using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Text.Json;
using Microsoft.Win32;

namespace SimpleFileExplorer
{
    public partial class OpenWithDialog : Form
    {
        private string filePath;
        private List<ProgramInfo> programs = new List<ProgramInfo>();
        private const string BUILTIN_EDITOR_PATH = "builtin://TextEditor";
        private const string BUILTIN_IMAGE_VIEWER_PATH = "builtin://ImageViewer";
    private const string BUILTIN_VIDEO_PLAYER_PATH = "builtin://VideoPlayer";
        private const string SYSTEM_DEFAULT_PATH = "system://default";

        public string SelectedProgramPath { get; private set; }
        public bool AlwaysUseThisProgram { get; private set; }
        public bool UseBuiltinEditor => SelectedProgramPath == BUILTIN_EDITOR_PATH;
        public bool UseBuiltinImageViewer => SelectedProgramPath == BUILTIN_IMAGE_VIEWER_PATH;
        public bool UseBuiltinVideoPlayer => SelectedProgramPath == BUILTIN_VIDEO_PLAYER_PATH;
        public bool UseSystemDefault => SelectedProgramPath == SYSTEM_DEFAULT_PATH;

        private string currentLanguage = "zh-CN";

        public OpenWithDialog(string filePath)
        {
            InitializeComponent();
            this.filePath = filePath;
            LoadLanguage();
            LoadPrograms();
            ApplyLanguage();
            this.listBoxPrograms.SelectedIndexChanged += listBoxPrograms_SelectedIndexChanged;
        }

        private void LoadLanguage()
        {
            string configFile = "UserSettings.json";
            try
            {
                if (File.Exists(configFile))
                {
                    string json = File.ReadAllText(configFile);
                    var config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config != null && config.ContainsKey("Language"))
                        currentLanguage = config["Language"];
                }
            }
            catch { currentLanguage = "zh-CN"; }
        }

        private bool IsEnglish() => currentLanguage == "en-US";

        private void ApplyLanguage()
        {
            bool en = IsEnglish();
            this.Text = en ? "Open with" : "打开方式";
            labelInstruction.Text = en ? "Choose the program you want to open this file with:" : "选择要用来打开此文件的程序：";
            btnOK.Text = en ? "OK" : "确定";
            btnCancel.Text = en ? "Cancel" : "取消";
            btnBrowse.Text = en ? "Browse..." : "浏览...";
            btnRemove.Text = en ? "Remove" : "移除";
            checkBoxAlwaysUse.Text = en ? "Always use this program" : "始终使用此程序打开";
        }

        private void LoadPrograms()
        {
            programs.Clear();
            bool en = IsEnglish();

            // 1. 内置文本编辑器（始终在第一位，不可移除）
            programs.Add(new ProgramInfo
            {
                Name = en ? "Built-in Text Editor" : "内置文本编辑器",
                Path = BUILTIN_EDITOR_PATH,
                RegistryValueName = null
            });

            // 2. 内置图片查看器（第二位，不可移除）
            programs.Add(new ProgramInfo
            {
                Name = en ? "Built-in Image Viewer" : "内置图片查看器",
                Path = BUILTIN_IMAGE_VIEWER_PATH,
                RegistryValueName = null
            });

            // 3. 内置视频播放器（第三位，不可移除）
            programs.Add(new ProgramInfo
            {
                Name = en ? "Built-in Video Player" : "内置视频播放器",
                Path = BUILTIN_VIDEO_PLAYER_PATH,
                RegistryValueName = null
            });

            // 3. 系统默认（第三位，不可移除）
            programs.Add(new ProgramInfo
            {
                Name = en ? "System Default" : "系统默认",
                Path = SYSTEM_DEFAULT_PATH,
                RegistryValueName = null
            });

            string ext = Path.GetExtension(filePath).ToLower();
            string openWithListKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\" + ext + @"\OpenWithList";
            HashSet<string> loadedPaths = new HashSet<string>();

            // 从注册表 OpenWithList 加载程序
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(openWithListKey))
            {
                if (key != null)
                {
                    foreach (string valueName in key.GetValueNames())
                    {
                        string progId = key.GetValue(valueName)?.ToString();
                        if (!string.IsNullOrEmpty(progId))
                        {
                            string appPath = GetAppPathFromProgId(progId);
                            if (!string.IsNullOrEmpty(appPath))
                            {
                                programs.Add(new ProgramInfo
                                {
                                    Name = Path.GetFileNameWithoutExtension(appPath),
                                    Path = appPath,
                                    RegistryValueName = valueName
                                });
                                loadedPaths.Add(appPath);
                            }
                        }
                    }
                }
            }

            // 添加记事本（如果不在注册表中）
            string notepadPath = FindExecutableInPath("notepad.exe");
            if (!string.IsNullOrEmpty(notepadPath) && !loadedPaths.Contains(notepadPath))
            {
                programs.Add(new ProgramInfo
                {
                    Name = en ? "Notepad" : "记事本",
                    Path = notepadPath,
                    RegistryValueName = null
                });
                loadedPaths.Add(notepadPath);
            }

            // 添加写字板（如果不在注册表中）
            string writePath = FindExecutableInPath("write.exe");
            if (!string.IsNullOrEmpty(writePath) && !loadedPaths.Contains(writePath))
            {
                programs.Add(new ProgramInfo
                {
                    Name = en ? "WordPad" : "写字板",
                    Path = writePath,
                    RegistryValueName = null
                });
                loadedPaths.Add(writePath);
            }

            // 加载 UserChoice（默认程序），插入到第三位之后
            string userChoiceKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\" + ext + @"\UserChoice";
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(userChoiceKey))
            {
                if (key != null)
                {
                    string progId = key.GetValue("Progid")?.ToString();
                    if (!string.IsNullOrEmpty(progId))
                    {
                        string appPath = GetAppPathFromProgId(progId);
                        if (!string.IsNullOrEmpty(appPath) && !loadedPaths.Contains(appPath))
                        {
                            // 插入到索引 3（系统默认之后）
                            programs.Insert(3, new ProgramInfo
                            {
                                Name = Path.GetFileNameWithoutExtension(appPath),
                                Path = appPath,
                                RegistryValueName = null
                            });
                        }
                    }
                }
            }

            RefreshProgramList();
        }

        private string FindExecutableInPath(string exeName)
        {
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (string.IsNullOrEmpty(pathEnv)) return null;
            foreach (string dir in pathEnv.Split(';'))
            {
                try
                {
                    string fullPath = Path.Combine(dir, exeName);
                    if (File.Exists(fullPath))
                        return fullPath;
                }
                catch { }
            }
            string sysPath = Path.Combine(Environment.SystemDirectory, exeName);
            if (File.Exists(sysPath))
                return sysPath;
            return null;
        }

        private string GetAppPathFromProgId(string progId)
        {
            string commandKey = @"\" + progId + @"\shell\open\command";
            using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(commandKey))
            {
                if (key != null)
                {
                    string command = key.GetValue("")?.ToString();
                    if (!string.IsNullOrEmpty(command))
                    {
                        command = command.Trim('"');
                        int spaceIdx = command.IndexOf(' ');
                        if (spaceIdx > 0)
                            command = command.Substring(0, spaceIdx);
                        if (File.Exists(command))
                            return command;
                    }
                }
            }
            return null;
        }

        private void RefreshProgramList()
        {
            listBoxPrograms.DataSource = null;
            listBoxPrograms.DataSource = programs;
            listBoxPrograms.DisplayMember = "Name";
            if (listBoxPrograms.Items.Count > 0)
                listBoxPrograms.SelectedIndex = 0;
            UpdateRemoveButtonState();
        }

        private void UpdateRemoveButtonState()
        {
            if (listBoxPrograms.SelectedItem == null)
            {
                btnRemove.Enabled = false;
                return;
            }
            var selected = (ProgramInfo)listBoxPrograms.SelectedItem;
            // 内置编辑器、内置图片查看器、系统默认不可移除
            btnRemove.Enabled = (selected.Path != BUILTIN_EDITOR_PATH &&
                                  selected.Path != BUILTIN_IMAGE_VIEWER_PATH &&
                                  selected.Path != SYSTEM_DEFAULT_PATH &&
                                  !string.IsNullOrEmpty(selected.RegistryValueName));
        }

        private void listBoxPrograms_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRemoveButtonState();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listBoxPrograms.SelectedItem == null) return;
            var selected = (ProgramInfo)listBoxPrograms.SelectedItem;

            if (selected.Path == BUILTIN_EDITOR_PATH)
            {
                MessageBox.Show(IsEnglish() ? "Cannot remove built-in editor." : "无法移除内置编辑器。",
                                IsEnglish() ? "Information" : "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selected.Path == BUILTIN_IMAGE_VIEWER_PATH)
            {
                MessageBox.Show(IsEnglish() ? "Cannot remove built-in image viewer." : "无法移除内置图片查看器。",
                                IsEnglish() ? "Information" : "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selected.Path == SYSTEM_DEFAULT_PATH)
            {
                MessageBox.Show(IsEnglish() ? "Cannot remove system default." : "无法移除系统默认。",
                                IsEnglish() ? "Information" : "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(selected.RegistryValueName))
            {
                MessageBox.Show(IsEnglish() ? "This program cannot be removed." : "此程序无法移除。",
                                IsEnglish() ? "Information" : "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string confirmMsg = IsEnglish() ? $"Remove '{selected.Name}' from the list?" : $"确定从列表中移除 '{selected.Name}' 吗？";
            if (MessageBox.Show(confirmMsg, IsEnglish() ? "Confirm Remove" : "确认移除",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string ext = Path.GetExtension(filePath).ToLower();
            string keyPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\" + ext + @"\OpenWithList";
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(keyPath, true))
                {
                    if (key != null)
                    {
                        key.DeleteValue(selected.RegistryValueName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法从注册表移除：{ex.Message}", IsEnglish() ? "Error" : "错误",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            programs.Remove(selected);
            RefreshProgramList();

            string successMsg = IsEnglish() ? $"'{selected.Name}' removed successfully." : $"已成功移除 '{selected.Name}'。";
            MessageBox.Show(successMsg, IsEnglish() ? "Information" : "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = IsEnglish() ? "Executable files (*.exe)|*.exe|All files (*.*)|*.*" : "可执行文件 (*.exe)|*.exe|所有文件 (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileToAdd = ofd.FileName;
                string name = Path.GetFileNameWithoutExtension(fileToAdd);

                if (programs.Exists(p => p.Path == fileToAdd))
                {
                    foreach (var item in programs)
                    {
                        if (item.Path == fileToAdd)
                        {
                            listBoxPrograms.SelectedItem = item;
                            break;
                        }
                    }
                    return;
                }

                string ext = Path.GetExtension(filePath).ToLower();
                string keyPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\" + ext + @"\OpenWithList";
                string newValueName = GetNextAvailableLetter(keyPath);
                if (newValueName == null)
                {
                    MessageBox.Show(IsEnglish() ? "Cannot add more programs." : "无法添加更多程序。",
                                    IsEnglish() ? "Error" : "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    using (RegistryKey key = Registry.CurrentUser.CreateSubKey(keyPath))
                    {
                        if (key != null)
                        {
                            key.SetValue(newValueName, Path.GetFileName(fileToAdd));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法写入注册表：{ex.Message}", IsEnglish() ? "Error" : "错误",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newProgram = new ProgramInfo
                {
                    Name = name,
                    Path = fileToAdd,
                    RegistryValueName = newValueName
                };
                programs.Add(newProgram);
                RefreshProgramList();
                listBoxPrograms.SelectedItem = newProgram;
            }
        }

        private string GetNextAvailableLetter(string keyPath)
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(keyPath))
            {
                if (key == null) return "a";
                string[] existing = key.GetValueNames();
                for (char c = 'a'; c <= 'z'; c++)
                {
                    string name = c.ToString();
                    if (!Array.Exists(existing, n => n.Equals(name, StringComparison.OrdinalIgnoreCase)))
                        return name;
                }
                return null;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (listBoxPrograms.SelectedItem == null)
            {
                MessageBox.Show(IsEnglish() ? "Please select a program" : "请选择一个程序",
                                IsEnglish() ? "Information" : "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SelectedProgramPath = ((ProgramInfo)listBoxPrograms.SelectedItem).Path;
            AlwaysUseThisProgram = checkBoxAlwaysUse.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }

        private class ProgramInfo
        {
            public string Name { get; set; }
            public string Path { get; set; }
            public string RegistryValueName { get; set; }
        }
    }
}
