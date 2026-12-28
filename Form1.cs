using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.Linq;

namespace SimpleFileExplorer
{
    public partial class Form1 : Form
    {
        private ImageList smallImageList;
        private ImageList largeImageList;
        private Stack<string> backStack = new Stack<string>();
        private Stack<string> forwardStack = new Stack<string>();
        private string currentPath = "";
        private List<string> clipboardPaths = new List<string>();
        private bool isCutOperation = false;
        private CancellationTokenSource currentLoadCts = null;
        private bool easterEggTriggered = false;
        private Dictionary<string, string> defaultApps = new Dictionary<string, string>();
        private readonly string defaultAppsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DefaultApps.json");

        private const string THIS_PC_TAG = "ThisPC";
        private const string FAVORITES_TAG = "FAVORITES";
        private bool _isThisPCView = false;
        private View _previousView = View.Details;
        private string[] _thisPCColumns = { "Name", "Available", "Total", "Percent" };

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



        private void ListView1_ItemDrag(object sender, ItemDragEventArgs e)
        {
            try
            {
                var items = listView1.SelectedItems;
                if (items.Count == 0) return;
                var paths = new List<string>();
                foreach (ListViewItem it in items)
                {
                    if (it.Tag != null) paths.Add(it.Tag.ToString());
                }
                if (paths.Count == 0) return;
                var data = new DataObject();
                data.SetData(DataFormats.FileDrop, paths.ToArray());
                // also set string[] in case internal handlers expect it
                data.SetData(typeof(string[]), paths.ToArray());
                DoDragDrop(data, DragDropEffects.Copy);
            }
            catch { }
        }

        private void AddFavorite(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                if (FavoritesManager.Add(path))
                {
                    SetStatusText(IsEnglish() ? "Added to favorites" : "已添加到收藏夹");
                }
            }
            catch { }
        }

        private void DisplayFavorites()
        {
            listView1.Items.Clear();
            smallImageList.Images.Clear();
            largeImageList.Images.Clear();
            foreach (var path in FavoritesManager.Favorites)
            {
                if (Directory.Exists(path) || File.Exists(path))
                {
                    var item = new ListViewItem(Path.GetFileName(path));
                    item.Tag = path;
                    item.SubItems.Add(Directory.Exists(path) ? "" : FormatSize(new FileInfo(path).Length));
                    item.SubItems.Add(Directory.Exists(path) ? "" : File.GetCreationTime(path).ToString());
                    item.SubItems.Add(Directory.Exists(path) ? "Folder" : "File");
                    listView1.Items.Add(item);
                }
            }
            UpdateCountLabel();
        }

        private void MenuItemAddToFavorites_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            string path = listView1.SelectedItems[0].Tag?.ToString();
            if (!string.IsNullOrEmpty(path))
            {
                AddFavorite(path);
                AddFavoriteNode(path);
            }
        }

        private void MenuItemRemoveFromFavorites_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            string path = listView1.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                if (FavoritesManager.Remove(path))
                {
                    // remove from list view
                    foreach (ListViewItem it in listView1.Items)
                    {
                        if (it.Tag != null && string.Equals(it.Tag.ToString(), path, StringComparison.OrdinalIgnoreCase))
                        {
                            listView1.Items.Remove(it);
                            break;
                        }
                    }
                    // remove from tree favorites node
                    var root = GetFavoritesRootNode();
                    if (root != null)
                    {
                        foreach (TreeNode child in root.Nodes)
                        {
                            if (child.Tag != null && string.Equals(child.Tag.ToString(), path, StringComparison.OrdinalIgnoreCase))
                            {
                                root.Nodes.Remove(child);
                                break;
                            }
                        }
                    }
                    SetStatusText(IsEnglish() ? "Removed from favorites" : "已从收藏夹移除");
                    UpdateCountLabel();
                }
            }
            catch { }
        }

        private void TreeView1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop) || e.Data.GetDataPresent(typeof(string[])))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void TreeView1_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                Point pt = treeView1.PointToClient(new Point(e.X, e.Y));
                TreeNode node = treeView1.GetNodeAt(pt);
                if (node == null) return;
                if (node.Tag != null && node.Tag.ToString() == FAVORITES_TAG)
                {
                    string[] files = null;
                    if (e.Data.GetDataPresent(DataFormats.FileDrop))
                        files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    else if (e.Data.GetDataPresent(typeof(string[])))
                        files = (string[])e.Data.GetData(typeof(string[]));
                    if (files == null) return;
                    foreach (var f in files)
                    {
                        AddFavorite(f);
                        AddFavoriteNode(f);
                    }
                    if (treeView1.SelectedNode == node) DisplayFavorites();
                }
            }
            catch { }
        }

        private TreeNode GetFavoritesRootNode()
        {
            foreach (TreeNode n in treeView1.Nodes)
            {
                if (n.Tag != null && n.Tag.ToString() == FAVORITES_TAG) return n;
            }
            return null;
        }

        private void AddFavoriteNode(string path)
        {
            try
            {
                var root = GetFavoritesRootNode();
                if (root == null) return;
                // avoid duplicates
                foreach (TreeNode child in root.Nodes)
                {
                    if (child.Tag != null && string.Equals(child.Tag.ToString(), path, StringComparison.OrdinalIgnoreCase)) return;
                }
                string name = Path.GetFileName(path);
                if (string.IsNullOrEmpty(name)) name = path;
                var node = new TreeNode(name) { Tag = path };
                try
                {
                    var icon = FileIconHelper.GetFileIcon(path, false);
                    if (icon != null)
                    {
                        string key = "fav_" + path.GetHashCode();
                        if (!treeImageList.Images.ContainsKey(key))
                            treeImageList.Images.Add(key, icon.ToBitmap());
                        node.ImageKey = key;
                        node.SelectedImageKey = key;
                    }
                }
                catch { }
                root.Nodes.Add(node);
                root.Expand();
            }
            catch { }
        }

        private string GetViewMode()
        {
            string configFile = "UserSettings.json";
            try
            {
                if (File.Exists(configFile))
                {
                    string json = File.ReadAllText(configFile);
                    var config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (config != null && config.ContainsKey("ViewMode"))
                        return config["ViewMode"];
                }
            }
            catch { }
            return "Details";
        }

        private bool IsEnglish() => GetCurrentLanguage() == "en-US";

        // ========== 视图模式应用 ==========

        private void ApplyViewMode(string viewMode)
        {
            switch (viewMode)
            {
                case "LargeIcon":
                    listView1.View = View.LargeIcon;
                    break;
                case "SmallIcon":
                    listView1.View = View.SmallIcon;
                    break;
                case "List":
                    listView1.View = View.List;
                    break;
                case "Tile":
                    listView1.View = View.Tile;
                    break;
                default:
                    listView1.View = View.Details;
                    break;
            }
        }

        private void ApplyViewModeFromSettings()
        {
            string viewMode = GetViewMode();
            ApplyViewMode(viewMode);
        }

        // ========== 语言切换 ==========

        private string GetTranslation(string key, params object[] args)
        {
            bool en = IsEnglish();
            var dict = new Dictionary<string, string[]>
            {
                ["Opening"] = new[] { "Opening {0}", "正在打开 {0}" },
                ["LoadComplete"] = new[] { "Load complete, {0} item(s)", "加载完成，共 {0} 个对象" },
                ["LoadCancelled"] = new[] { "Load cancelled", "加载已取消" },
                ["LoadFailed"] = new[] { "Load failed", "加载失败" },
                ["Ready"] = new[] { "Ready", "就绪" },
                ["Cut"] = new[] { "Cut {0} item(s)", "已剪切 {0} 个项目" },
                ["Copied"] = new[] { "Copied {0} item(s)", "已复制 {0} 个项目" },
                ["Pasting"] = new[] { "Pasting {0} item(s)...", "正在粘贴 {0} 个项目..." },
                ["PasteComplete"] = new[] { "Paste complete", "粘贴完成" },
                ["Deleting"] = new[] { "Deleting...", "正在删除..." },
                ["DeleteComplete"] = new[] { "Delete complete", "删除完成" },
                ["FolderCreated"] = new[] { "Folder created: {0}", "已创建文件夹：{0}" },
                ["FileCreated"] = new[] { "File created: {0}", "已创建文件：{0}" },
                ["RenamedTo"] = new[] { "Renamed to: {0}", "已重命名为：{0}" },
                ["Copying"] = new[] { "Copying {0} item(s)...", "正在复制 {0} 个项目..." },
                ["CopyComplete"] = new[] { "Copy complete", "复制完成" },
                ["CancellingLoad"] = new[] { "Cancelling load...", "正在取消加载..." },
                ["LoadingSubfolders"] = new[] { "Loading subfolders...", "加载子文件夹..." },
                ["LoadingSubfoldersComplete"] = new[] { "Load complete, {0} folder(s)", "加载完成，共 {0} 个文件夹" }
            };

            if (dict.ContainsKey(key))
            {
                string text = en ? dict[key][0] : dict[key][1];
                return args.Length > 0 ? string.Format(text, args) : text;
            }
            return key;
        }

        private string GetMessageText(string key, params object[] args)
        {
            bool en = IsEnglish();
            var dict = new Dictionary<string, string[]>
            {
                ["CannotOpenFile"] = new[] { "Cannot open file: {0}", "无法打开文件：{0}" },
                ["CannotAccessFolder"] = new[] { "Cannot access folder: {0}", "无法访问文件夹：{0}" },
                ["PathNotExist"] = new[] { "Path does not exist", "路径不存在" },
                ["ConfirmDelete"] = new[] { "Are you sure you want to delete {0} item(s)?", "确定删除 {0} 个项目？" },
                ["DeleteConfirmTitle"] = new[] { "Confirm Delete", "确认删除" },
                ["InvalidNameChars"] = new[] { "File name cannot contain any of the following characters: \\ / : * ? \" < > |", "文件名不能包含以下字符：\\ / : * ? \" < > |" },
                ["InvalidNameTitle"] = new[] { "Invalid name", "无效名称" },
                ["TargetExists"] = new[] { "Target file or folder already exists", "目标文件或文件夹已存在" },
                ["RenameFailedTitle"] = new[] { "Rename failed", "重命名失败" },
                ["RenameFailed"] = new[] { "Rename failed: {0}", "重命名失败：{0}" },
                ["PropertiesTitle"] = new[] { "Properties", "属性" },
                ["ErrorTitle"] = new[] { "Error", "错误" },
                ["InfoTitle"] = new[] { "Information", "提示" },
                ["LanguageChanged"] = new[] { "Language changed", "语言已切换" }
            };

            if (dict.ContainsKey(key))
            {
                string text = en ? dict[key][0] : dict[key][1];
                return args.Length > 0 ? string.Format(text, args) : text;
            }
            return key;
        }

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadDefaultApps();
            FavoritesManager.Load();
            LoadDrives();

            // 应用视图设置
            ApplyViewModeFromSettings();

            // 按钮事件
            btnBack.Click += BtnBack_Click;
            btnForward.Click += BtnForward_Click;
            btnUp.Click += BtnUp_Click;
            btnStop.Click += BtnStop_Click;
            btnRefresh.Click += BtnRefresh_Click;

            // 设置按钮（请确保设计器中按钮名称为 tsbSettings）
            if (tsbSettings != null)
                tsbSettings.Click += TsbSettings_Click;

            // 右键菜单事件
            menuItemOpen.Click += MenuItemOpen_Click;
            menuItemOpenWith.Click += MenuItemOpenWith_Click;
            menuItemCut.Click += MenuItemCut_Click;
            menuItemCopy.Click += MenuItemCopy_Click;
            menuItemPaste.Click += MenuItemPaste_Click;
            menuItemDelete.Click += MenuItemDelete_Click;
            menuItemNewFolder.Click += MenuItemNewFolder_Click;
            menuItemNewFile.Click += MenuItemNewFile_Click;
            menuItemRename.Click += MenuItemRename_Click;
            menuItemProperties.Click += MenuItemProperties_Click;
            try { menuItemRemoveFromFavorites.Click += MenuItemRemoveFromFavorites_Click; } catch { }

            contextMenuListView.Opening += ContextMenuListView_Opening;

            this.Resize += Form1_Resize;
            this.ResizeEnd += Form1_ResizeEnd;
            listView1.DragEnter += ListView_DragEnter;
            listView1.DragDrop += ListView_DragDrop;
            listView1.ItemDrag += ListView1_ItemDrag;
            // Tree drag/drop for adding to favorites
            treeView1.DragEnter += TreeView1_DragEnter;
            treeView1.DragDrop += TreeView1_DragDrop;
            // Context menu add to favorites
            try { menuItemAddToFavorites.Click += MenuItemAddToFavorites_Click; } catch { }
            listView1.AllowDrop = true;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            var theme = ThemeManager.GetThemeFromConfig();
            ThemeManager.SetTheme(theme);

            listView1.ContextMenuStrip = this.contextMenuListView;

            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            bool en = IsEnglish();

            this.Text = en ? "Simple File Explorer" : "精简文件资源管理器";
            btnStop.Text = en ? "Stop" : "停止";
            btnRefresh.Text = en ? "Refresh" : "刷新";
            if (tsbSettings != null) tsbSettings.Text = en ? "Settings" : "设置";
            helpMenu.Text = en ? "Help" : "帮助";
            aboutMenuItem.Text = en ? "About" : "关于";
            statusLabel.Text = en ? "Ready" : "就绪";

            menuItemOpen.Text = en ? "Open" : "打开";
            menuItemOpenWith.Text = en ? "Open with..." : "打开方式";
            menuItemCut.Text = en ? "Cut" : "剪切";
            menuItemCopy.Text = en ? "Copy" : "复制";
            menuItemPaste.Text = en ? "Paste" : "粘贴";
            menuItemDelete.Text = en ? "Delete" : "删除";
            menuItemNewFolder.Text = en ? "New Folder" : "新建文件夹";
            menuItemNewFile.Text = en ? "New File" : "新建文件";
            menuItemRename.Text = en ? "Rename" : "重命名";
            menuItemProperties.Text = en ? "Properties" : "属性";

            if (listView1.Columns.Count >= 4)
            {
                listView1.Columns[0].Text = en ? "Name" : "名称";
                listView1.Columns[1].Text = en ? "Date Modified" : "修改日期";
                listView1.Columns[2].Text = en ? "Type" : "类型";
                listView1.Columns[3].Text = en ? "Size" : "大小";
            }

            if (!string.IsNullOrEmpty(currentPath) && Directory.Exists(currentPath))
                _ = LoadFilesAndFoldersAsync(currentPath, CancellationToken.None);
            else
                UpdateCountLabel();
        }

        private void LoadThisPC()
        {
            // 保存当前视图模式
            _previousView = listView1.View;
            _isThisPCView = true;

            listView1.BeginUpdate();
            try
            {
                listView1.Items.Clear();
                listView1.Columns.Clear();

                bool en = IsEnglish();
                // 添加列
                listView1.Columns.Add(en ? "Drive" : "驱动器", 150);
                listView1.Columns.Add(en ? "Available" : "可用空间", 120);
                listView1.Columns.Add(en ? "Total" : "总空间", 120);
                listView1.Columns.Add(en ? "Free %" : "可用百分比", 100);

                // 获取所有驱动器
                DriveInfo[] drives = DriveInfo.GetDrives();
                foreach (DriveInfo drive in drives)
                {
                    if (!drive.IsReady) continue; // 跳过未就绪（如空光驱）
                    ListViewItem item = new ListViewItem(drive.Name);
                    try
                    {
                        long free = drive.AvailableFreeSpace;
                        long total = drive.TotalSize;
                        string freeStr = FormatSize(free);
                        string totalStr = FormatSize(total);
                        double percent = (double)free / total * 100;
                        item.SubItems.Add(freeStr);
                        item.SubItems.Add(totalStr);
                        item.SubItems.Add($"{percent:F1}%");
                    }
                    catch
                    {
                        item.SubItems.Add("N/A");
                        item.SubItems.Add("N/A");
                        item.SubItems.Add("N/A");
                    }
                    // 添加驱动器图标
                    Icon icon = FileIconHelper.GetDriveIcon(drive.Name, listView1.View != View.SmallIcon);
                    if (icon != null)
                    {
                        smallImageList.Images.Add(icon);
                        largeImageList.Images.Add(icon);
                        item.ImageIndex = smallImageList.Images.Count - 1;
                    }
                    item.Tag = drive.Name; // 存储驱动路径
                    listView1.Items.Add(item);
                }

                listView1.View = View.Details; // 强制详细信息模式以显示列
                                               // 调整列宽
                foreach (ColumnHeader col in listView1.Columns)
                    col.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);

                // 更新状态栏
                UpdateCountLabel();
                SetStatusText(IsEnglish() ? "This PC" : "此电脑");
            }
            finally
            {
                listView1.EndUpdate();
            }
        }

        private void TsbSettings_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm())
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    ApplyLanguage();
                    ApplyViewModeFromSettings();
                    var theme = ThemeManager.GetThemeFromConfig();
                    ThemeManager.SetTheme(theme);
                    if (!string.IsNullOrEmpty(currentPath) && Directory.Exists(currentPath))
                        _ = LoadFilesAndFoldersAsync(currentPath, CancellationToken.None);
                }
            }
        }

        private void InitializeCustomComponents()
        {
            smallImageList = new ImageList();
            largeImageList = new ImageList();
            smallImageList.ColorDepth = ColorDepth.Depth32Bit;
            largeImageList.ColorDepth = ColorDepth.Depth32Bit;
            smallImageList.TransparentColor = Color.Transparent;
            largeImageList.TransparentColor = Color.Transparent;
            smallImageList.ImageSize = new Size(16, 16);
            largeImageList.ImageSize = new Size(32, 32);
            listView1.SmallImageList = smallImageList;
            listView1.LargeImageList = largeImageList;
            listView1.BackColor = SystemColors.Window;
            listView1.OwnerDraw = false;
            listView1.Columns.Add("", 300);
            listView1.Columns.Add("", 150);
            listView1.Columns.Add("", 100);
            listView1.Columns.Add("", 100);
            listView1.FullRowSelect = true;
            listView1.View = View.Details;
            listView1.HideSelection = false;
            listView1.LabelEdit = true;
            listView1.AfterLabelEdit += ListView1_AfterLabelEdit;
            textPath.KeyPress += TxtPath_KeyPress;
            listView1.DoubleClick += ListView1_DoubleClick;
            treeView1.AfterSelect += TreeView1_AfterSelect;
            treeView1.AfterExpand += TreeView1_AfterExpand;
            treeImageList.ImageSize = new Size(16, 16);
        }

        private void LoadDefaultApps()
        {
            try
            {
                if (File.Exists(defaultAppsFile))
                {
                    string json = File.ReadAllText(defaultAppsFile);
                    defaultApps = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (defaultApps == null) defaultApps = new Dictionary<string, string>();
                }
            }
            catch { defaultApps = new Dictionary<string, string>(); }
        }

        private void SaveDefaultApps()
        {
            try
            {
                string json = JsonSerializer.Serialize(defaultApps, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(defaultAppsFile, json);
            }
            catch { }
        }

        private void SetDefaultApp(string extension, string programPath)
        {
            if (string.IsNullOrEmpty(extension)) return;
            extension = extension.ToLower();
            if (string.IsNullOrEmpty(programPath))
                defaultApps.Remove(extension);
            else
                defaultApps[extension] = programPath;
            SaveDefaultApps();
        }

        private string GetDefaultApp(string extension)
        {
            if (string.IsNullOrEmpty(extension)) return null;
            extension = extension.ToLower();
            return defaultApps.ContainsKey(extension) ? defaultApps[extension] : null;
        }

        private void OpenFileWith(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();

            // ===== 可执行文件直接运行 =====
            string[] executableExts = { ".exe", ".com", ".bat", ".cmd", ".msi" };
            if (Array.Exists(executableExts, e => e == ext))
            {
                try
                {
                    System.Diagnostics.Process.Start(filePath);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法启动程序：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string[] audioExts = { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a" };
            if (Array.Exists(audioExts, e => e == ext))
            {
                try
                {
                    var player = new AudioPlayer(filePath);
                    player.Show();
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开音频文件：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string[] videoExts = { ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".webm", ".flv" };
            if (Array.Exists(videoExts, e => e == ext))
            {
                try
                {
                    var vplayer = new VideoPlayer(filePath);
                    vplayer.Show();
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开视频文件：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // ===== 检查是否设置了默认程序 =====
            string defaultProgram = GetDefaultApp(ext);

            // 如果默认程序是内置图片查看器
            if (!string.IsNullOrEmpty(defaultProgram) && defaultProgram == "builtin://ImageViewer")
            {
                try
                {
                    var viewer = new ImageViewer(filePath);
                    viewer.Show();
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开图片：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 如果默认程序是内置视频播放器
            if (!string.IsNullOrEmpty(defaultProgram) && defaultProgram == "builtin://VideoPlayer")
            {
                try
                {
                    var vplayer = new VideoPlayer(filePath);
                    vplayer.Show();
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开视频：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 如果默认程序是内置文本编辑器
            if (!string.IsNullOrEmpty(defaultProgram) && defaultProgram == "builtin://TextEditor")
            {
                ShowTextEditor(filePath);
                return;
            }

            // .txt 文件且没有默认程序时，直接用内置编辑器
            if (ext == ".txt" && string.IsNullOrEmpty(defaultProgram))
            {
                ShowTextEditor(filePath);
                return;
            }

            // 如果有有效的默认程序（真实 exe）
            if (!string.IsNullOrEmpty(defaultProgram) && File.Exists(defaultProgram))
            {
                try
                {
                    System.Diagnostics.Process.Start(defaultProgram, $"\"{filePath}\"");
                    return;
                }
                catch
                {
                    SetDefaultApp(ext, null);
                }
            }

            // ===== 弹出打开方式对话框 =====
            using (var dialog = new OpenWithDialog(filePath))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // 如果用户选择了“始终使用此程序”，保存设置
                    if (dialog.AlwaysUseThisProgram)
                    {
                        SetDefaultApp(ext, dialog.SelectedProgramPath);
                    }

                    // 处理四种情况：系统默认、内置图片查看器、内置编辑器、自定义程序
                    if (dialog.UseSystemDefault)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = filePath,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"无法打开文件：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (dialog.UseBuiltinImageViewer)
                    {
                        try
                        {
                            var viewer = new ImageViewer(filePath);
                            viewer.Show();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"无法打开图片：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (dialog.UseBuiltinEditor)
                    {
                        ShowTextEditor(filePath);
                    }
                    else
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(dialog.SelectedProgramPath, $"\"{filePath}\"");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(GetMessageText("CannotOpenFile", ex.Message), GetMessageText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void ShowTextEditor(string filePath)
        {
            var editor = new TextEditor(filePath);
            editor.Show();
        }

        private void MenuItemOpen_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            string tag = listView1.SelectedItems[0].Tag.ToString();
            if (Directory.Exists(tag))
                EnterFolder(tag);
            else if (File.Exists(tag))
                OpenFileWith(tag);
        }

        private void MenuItemOpenWith_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            string filePath = listView1.SelectedItems[0].Tag.ToString();
            if (File.Exists(filePath))
            {
                using (var dialog = new OpenWithDialog(filePath))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        if (dialog.AlwaysUseThisProgram)
                        {
                            string ext = Path.GetExtension(filePath).ToLower();
                            SetDefaultApp(ext, dialog.SelectedProgramPath);
                        }

                        // ===== 新增：处理系统默认 =====
                        if (dialog.UseSystemDefault)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = filePath,
                                    UseShellExecute = true
                                });
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"无法打开文件：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else if (dialog.UseBuiltinEditor)
                        {
                            ShowTextEditor(filePath);
                        }
                        else
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(dialog.SelectedProgramPath, $"\"{filePath}\"");
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"无法打开文件：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void MenuItemCut_Click(object sender, EventArgs e)
        {
            clipboardPaths.Clear();
            foreach (ListViewItem item in listView1.SelectedItems)
                if (item.Tag != null) clipboardPaths.Add(item.Tag.ToString());
            isCutOperation = true;
            SetStatusText(GetTranslation("Cut", clipboardPaths.Count));
        }

        private void MenuItemCopy_Click(object sender, EventArgs e)
        {
            clipboardPaths.Clear();
            foreach (ListViewItem item in listView1.SelectedItems)
                if (item.Tag != null) clipboardPaths.Add(item.Tag.ToString());
            isCutOperation = false;
            SetStatusText(GetTranslation("Copied", clipboardPaths.Count));
        }

        private async void MenuItemPaste_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPath)) return;
            List<string> sourcePaths = new List<string>();
            if (clipboardPaths.Count > 0) sourcePaths.AddRange(clipboardPaths);
            else if (Clipboard.ContainsFileDropList())
            {
                var files = Clipboard.GetFileDropList();
                foreach (string f in files) sourcePaths.Add(f);
            }
            if (sourcePaths.Count == 0) return;

            SetStatusText(GetTranslation("Pasting", sourcePaths.Count));
            ShowProgress(true);
            SetProgressValue(0, sourcePaths.Count);
            await Task.Run(() =>
            {
                int cur = 0;
                foreach (string src in sourcePaths)
                {
                    try
                    {
                        string dest = Path.Combine(currentPath, Path.GetFileName(src));
                        if (isCutOperation)
                        {
                            if (Directory.Exists(src)) Directory.Move(src, dest);
                            else File.Move(src, dest);
                        }
                        else
                        {
                            if (Directory.Exists(src)) CopyDirectory(src, dest);
                            else File.Copy(src, dest, true);
                        }
                    }
                    catch { }
                    cur++;
                    SetProgressValue(cur, sourcePaths.Count);
                }
                if (isCutOperation) { clipboardPaths.Clear(); isCutOperation = false; }
            });
            await NavigateToPathAsync(currentPath);
            SetStatusText(GetTranslation("PasteComplete"));
            ShowProgress(false);
            await Task.Delay(2000);
            SetStatusText(GetTranslation("Ready"));
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (string file in Directory.GetFiles(sourceDir))
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            foreach (string subDir in Directory.GetDirectories(sourceDir))
                CopyDirectory(subDir, Path.Combine(destDir, Path.GetFileName(subDir)));
        }

        private async void MenuItemDelete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            var result = MessageBox.Show(GetMessageText("ConfirmDelete", listView1.SelectedItems.Count),
                                         GetMessageText("DeleteConfirmTitle"),
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;
            SetStatusText(GetTranslation("Deleting"));
            ShowProgress(true);
            SetProgressValue(0, listView1.SelectedItems.Count);
            await Task.Run(() =>
            {
                int cur = 0;
                foreach (ListViewItem item in listView1.SelectedItems)
                {
                    try
                    {
                        string path = item.Tag.ToString();
                        if (Directory.Exists(path)) Directory.Delete(path, true);
                        else if (File.Exists(path)) File.Delete(path);
                    }
                    catch { }
                    cur++;
                    SetProgressValue(cur, listView1.SelectedItems.Count);
                }
            });
            await NavigateToPathAsync(currentPath);
            SetStatusText(GetTranslation("DeleteComplete"));
            ShowProgress(false);
            await Task.Delay(2000);
            SetStatusText(GetTranslation("Ready"));
        }

        private async void MenuItemNewFolder_Click(object sender, EventArgs e)
        {
            string folderName = IsEnglish() ? "New Folder" : "新建文件夹";
            string newPath = Path.Combine(currentPath, folderName);
            int i = 1;
            while (Directory.Exists(newPath))
                newPath = Path.Combine(currentPath, $"{folderName} ({i++})");
            Directory.CreateDirectory(newPath);
            await NavigateToPathAsync(currentPath);
            SetStatusText(GetTranslation("FolderCreated", Path.GetFileName(newPath)));
            await Task.Delay(2000);
            SetStatusText(GetTranslation("Ready"));
        }

        private async void MenuItemNewFile_Click(object sender, EventArgs e)
        {
            string fileName = IsEnglish() ? "New File.txt" : "新建文件.txt";
            string newPath = Path.Combine(currentPath, fileName);
            int i = 1;
            while (File.Exists(newPath))
            {
                string name = Path.GetFileNameWithoutExtension(fileName);
                string ext = Path.GetExtension(fileName);
                newPath = Path.Combine(currentPath, $"{name} ({i++}){ext}");
            }
            File.WriteAllText(newPath, "");
            await NavigateToPathAsync(currentPath);
            SetStatusText(GetTranslation("FileCreated", Path.GetFileName(newPath)));
            await Task.Delay(2000);
            SetStatusText(GetTranslation("Ready"));
        }

        private void MenuItemRename_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0) listView1.SelectedItems[0].BeginEdit();
        }

        private void ListView1_AfterLabelEdit(object sender, LabelEditEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Label)) return;
            if (e.Label.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show(GetMessageText("InvalidNameChars"), GetMessageText("InvalidNameTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.CancelEdit = true;
                return;
            }
            ListViewItem item = listView1.Items[e.Item];
            string oldPath = item.Tag.ToString();
            string newPath = Path.Combine(Path.GetDirectoryName(oldPath), e.Label);
            if (File.Exists(newPath) || Directory.Exists(newPath))
            {
                MessageBox.Show(GetMessageText("TargetExists"), GetMessageText("RenameFailedTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.CancelEdit = true;
                return;
            }
            try
            {
                if (Directory.Exists(oldPath)) Directory.Move(oldPath, newPath);
                else File.Move(oldPath, newPath);
                item.Text = e.Label;
                item.Tag = newPath;
                SetStatusText(GetTranslation("RenamedTo", e.Label));
            }
            catch (Exception ex)
            {
                MessageBox.Show(GetMessageText("RenameFailed", ex.Message), GetMessageText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.CancelEdit = true;
            }
        }

        private void MenuItemProperties_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            string tag = listView1.SelectedItems[0].Tag?.ToString();
            if (string.IsNullOrEmpty(tag)) return;

            // 判断是否为驱动器（格式：X:\）
            bool isDrive = (tag.Length == 3 && tag[1] == ':' && tag[2] == '\\');
            if (isDrive)
            {
                DriveInfo drive = new DriveInfo(tag);
                if (!drive.IsReady)
                {
                    MessageBox.Show(IsEnglish() ? "Drive is not ready." : "驱动器未就绪。",
                                    IsEnglish() ? "Information" : "提示",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string msg;
                if (IsEnglish())
                {
                    msg = $"Drive: {drive.Name}\n" +
                          $"Label: {drive.VolumeLabel}\n" +
                          $"File system: {drive.DriveFormat}\n" +
                          $"Total space: {FormatSize(drive.TotalSize)}\n" +
                          $"Free space: {FormatSize(drive.AvailableFreeSpace)}\n" +
                          $"Free percent: {((double)drive.AvailableFreeSpace / drive.TotalSize * 100):F1}%";
                }
                else
                {
                    msg = $"盘符：{drive.Name}\n" +
                          $"盘名：{drive.VolumeLabel}\n" +
                          $"文件系统：{drive.DriveFormat}\n" +
                          $"总空间：{FormatSize(drive.TotalSize)}\n" +
                          $"可用空间：{FormatSize(drive.AvailableFreeSpace)}\n" +
                          $"可用百分比：{((double)drive.AvailableFreeSpace / drive.TotalSize * 100):F1}%";
                }
                MessageBox.Show(msg, IsEnglish() ? "Properties" : "属性", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 原有文件/文件夹属性逻辑
            bool isFolder = Directory.Exists(tag);
            string path = tag;
            string msg2;
            if (isFolder)
            {
                if (IsEnglish())
                {
                    msg2 = $"Name: {Path.GetFileName(path)}\nLocation: {path}\nCreated: {Directory.GetCreationTime(path)}\n" +
                           $"Contains {Directory.GetDirectories(path).Length} folder(s), {Directory.GetFiles(path).Length} file(s)";
                }
                else
                {
                    msg2 = $"名称：{Path.GetFileName(path)}\n位置：{path}\n创建时间：{Directory.GetCreationTime(path)}\n" +
                           $"包含 {Directory.GetDirectories(path).Length} 个文件夹，{Directory.GetFiles(path).Length} 个文件";
                }
            }
            else
            {
                var info = new FileInfo(path);
                if (IsEnglish())
                {
                    msg2 = $"Name: {Path.GetFileName(path)}\nLocation: {path}\nSize: {FormatSize(info.Length)}\nCreated: {info.CreationTime}";
                }
                else
                {
                    msg2 = $"名称：{Path.GetFileName(path)}\n位置：{path}\n大小：{FormatSize(info.Length)}\n创建时间：{info.CreationTime}";
                }
            }
            MessageBox.Show(msg2, IsEnglish() ? "Properties" : "属性", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ListView_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private async void ListView_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files == null) return;
            SetStatusText(GetTranslation("Copying", files.Length));
            ShowProgress(true);
            SetProgressValue(0, files.Length);
            await Task.Run(() =>
            {
                int cur = 0;
                foreach (string src in files)
                {
                    string dest = Path.Combine(currentPath, Path.GetFileName(src));
                    try
                    {
                        if (Directory.Exists(src)) CopyDirectory(src, dest);
                        else File.Copy(src, dest, true);
                    }
                    catch { }
                    cur++;
                    SetProgressValue(cur, files.Length);
                }
            });
            await NavigateToPathAsync(currentPath);
            SetStatusText(GetTranslation("CopyComplete"));
            ShowProgress(false);
            await Task.Delay(2000);
            SetStatusText(GetTranslation("Ready"));
        }

        private void SetStatusText(string text)
        {
            if (statusStrip.InvokeRequired) statusStrip.Invoke(new Action(() => statusLabel.Text = text));
            else statusLabel.Text = text;
        }

        private void ShowProgress(bool show)
        {
            if (statusStrip.InvokeRequired) statusStrip.Invoke(new Action(() => statusProgressBar.Visible = show));
            else statusProgressBar.Visible = show;
        }

        private void SetProgressValue(int value, int maximum)
        {
            if (statusStrip.InvokeRequired)
                statusStrip.Invoke(new Action(() => { statusProgressBar.Maximum = maximum; statusProgressBar.Value = value; }));
            else { statusProgressBar.Maximum = maximum; statusProgressBar.Value = value; }
        }

        private void UpdateCountLabel()
        {
            int folders = 0, files = 0;
            foreach (ListViewItem item in listView1.Items)
                if (item.Tag != null && Directory.Exists(item.Tag.ToString())) folders++;
                else if (item.Tag != null) files++;
            string text;
            if (IsEnglish())
                text = $"{listView1.Items.Count} item(s) ({folders} folder(s), {files} file(s))";
            else
                text = $"{listView1.Items.Count} 个对象 ({folders} 个文件夹, {files} 个文件)";
            if (statusStrip.InvokeRequired) statusStrip.Invoke(new Action(() => statusCountLabel.Text = text));
            else statusCountLabel.Text = text;
        }

        private async void BtnBack_Click(object sender, EventArgs e)
        {
            if (backStack.Count > 0)
            {
                forwardStack.Push(currentPath);
                await NavigateToPathAsync(backStack.Pop());
                UpdateButtonState();
            }
        }

        private async void BtnForward_Click(object sender, EventArgs e)
        {
            if (forwardStack.Count > 0)
            {
                backStack.Push(currentPath);
                await NavigateToPathAsync(forwardStack.Pop());
                UpdateButtonState();
            }
        }

        private async void BtnUp_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentPath))
            {
                string parent = Directory.GetParent(currentPath)?.FullName;
                if (!string.IsNullOrEmpty(parent))
                {
                    backStack.Push(currentPath);
                    forwardStack.Clear();
                    await NavigateToPathAsync(parent);
                    UpdateButtonState();
                }
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            if (currentLoadCts != null)
            {
                currentLoadCts.Cancel();
                SetStatusText(GetTranslation("CancellingLoad"));
                btnStop.Enabled = false;
            }
        }

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentPath) && Directory.Exists(currentPath))
            {
                if (currentLoadCts != null)
                {
                    currentLoadCts.Cancel();
                    await Task.Delay(100);
                }
                await NavigateToPathAsync(currentPath);
            }
        }

        private async Task NavigateToPathAsync(string path)
        {
            if (Directory.Exists(path))
            {
                if (currentLoadCts != null)
                {
                    currentLoadCts.Cancel();
                    currentLoadCts.Dispose();
                    currentLoadCts = null;
                }
                currentLoadCts = new CancellationTokenSource();
                var token = currentLoadCts.Token;

                currentPath = path;
                textPath.Text = path;
                btnStop.Enabled = true;
                btnRefresh.Enabled = true;

                await LoadFilesAndFoldersAsync(path, token);

                // 加载完成后的一些清理
                btnStop.Enabled = false;
                SelectTreeNodeByPath(path);
                // ★ 不再在这里调用 UpdateButtonState()，由 LoadFilesAndFoldersAsync 的 finally 负责
            }
        }

        private async Task LoadFilesAndFoldersAsync(string path, CancellationToken cancellationToken)
        {
            if (_isThisPCView || listView1.Columns.Count != 4 || listView1.Columns[0].Text != (IsEnglish() ? "Name" : "名称"))
            {
                _isThisPCView = false;
                listView1.BeginUpdate();
                listView1.Columns.Clear();
                listView1.Columns.Add(IsEnglish() ? "Name" : "名称", 300);
                listView1.Columns.Add(IsEnglish() ? "Date Modified" : "修改日期", 150);
                listView1.Columns.Add(IsEnglish() ? "Type" : "类型", 100);
                listView1.Columns.Add(IsEnglish() ? "Size" : "大小", 100);
                // 恢复之前的视图模式（如果保存过）
                if (_previousView != View.Details)
                    listView1.View = _previousView;
                else
                    listView1.View = View.Details; // 默认详细信息
                listView1.EndUpdate();
            }

            bool en = IsEnglish();
            string folderText = en ? "Folder" : "文件夹";
            string fileText = en ? "file" : "文件";

            SetStatusText(GetTranslation("Opening", path));
            ShowProgress(true);
            SetProgressValue(0, 100);

            try
            {
                var itemsToAdd = await Task.Run(() =>
                {
                    var result = new List<ListViewItem>();
                    string[] dirs;
                    string[] files;

                    // 获取目录列表（如果某个目录访问被拒绝，跳过它）
                    try
                    {
                        dirs = Directory.GetDirectories(path);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        dirs = new string[0];
                    }
                    catch (Exception)
                    {
                        dirs = new string[0];
                    }

                    // 获取文件列表
                    try
                    {
                        files = Directory.GetFiles(path);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        files = new string[0];
                    }
                    catch (Exception)
                    {
                        files = new string[0];
                    }

                    int total = dirs.Length + files.Length;

                    // 处理文件夹（在后台线程完成所有操作）
                    foreach (string dir in dirs)
                    {
                        if (cancellationToken.IsCancellationRequested) return null;
                        try
                        {
                            var info = new DirectoryInfo(dir);
                            var item = new ListViewItem(info.Name);
                            item.SubItems.Add(info.LastWriteTime.ToString());
                            item.SubItems.Add(folderText);
                            item.SubItems.Add("");
                            item.Tag = dir;
                            // 在后台获取图标
                            try
                            {
                                var icon = FileIconHelper.GetFolderIcon();
                                if (icon != null)
                                {

                                }
                            }
                            catch { }
                            result.Add(item);
                        }
                        catch (Exception)
                        {
                            // 单个文件夹访问失败，跳过
                            continue;
                        }
                    }

                    // 处理文件
                    foreach (string file in files)
                    {
                        if (cancellationToken.IsCancellationRequested) return null;
                        try
                        {
                            var info = new FileInfo(file);
                            var item = new ListViewItem(info.Name);
                            item.SubItems.Add(info.LastWriteTime.ToString());
                            string ext = info.Extension.ToUpper().TrimStart('.');
                            item.SubItems.Add(string.IsNullOrEmpty(ext) ? fileText : $"{ext} {fileText}");
                            item.SubItems.Add(FormatSize(info.Length));
                            item.Tag = file;
                            result.Add(item);
                        }
                        catch (Exception)
                        {
                            continue;
                        }
                    }

                    return result;
                }, cancellationToken);

                if (itemsToAdd == null || itemsToAdd.Count == 0)
                {
                    SetStatusText(en ? "No items found" : "未找到任何项目");
                    ShowProgress(false);
                    await Task.Delay(2000);
                    SetStatusText(GetTranslation("Ready"));
                    return;
                }

                // ---- 一次性提交到 UI 线程 ----
                listView1.Invoke(new Action(() =>
                {
                    listView1.BeginUpdate();

                    try
                    {
                        listView1.Items.Clear();
                        smallImageList.Images.Clear();
                        largeImageList.Images.Clear();

                        int total = itemsToAdd.Count;
                        int idx = 0;

                        foreach (var item in itemsToAdd)
                        {
                            string tagPath = item.Tag?.ToString();
                            if (string.IsNullOrEmpty(tagPath))
                            {
                                listView1.Items.Add(item);
                                idx++;
                                continue;
                            }

                            // 获取图标（这里仍然是 UI 线程，但因为我们已经收集好了，只用一次 Invoke，时间可控）
                            Icon icon = null;
                            try
                            {
                                if (Directory.Exists(tagPath))
                                    icon = FileIconHelper.GetFolderIcon();
                                else if (File.Exists(tagPath))
                                    icon = FileIconHelper.GetFileIcon(tagPath);
                            }
                            catch { }

                            if (icon != null)
                            {
                                smallImageList.Images.Add(icon);
                                largeImageList.Images.Add(icon);
                                item.ImageIndex = smallImageList.Images.Count - 1;
                            }

                            listView1.Items.Add(item);
                            idx++;
                            SetProgressValue(idx * 100 / total, 100);
                        }

                        if (listView1.View == View.Details) AdjustColumnWidths();
                        UpdateCountLabel();
                        SetStatusText(GetTranslation("LoadComplete", total));
                    }
                    finally
                    {
                        listView1.EndUpdate();
                    }
                }));
            }
            catch (OperationCanceledException)
            {
                SetStatusText(GetTranslation("LoadCancelled"));
            }
            catch (Exception ex)
            {
                string errorMsg = IsEnglish() ? $"Cannot access folder: {ex.Message}" : $"无法访问文件夹：{ex.Message}";
                MessageBox.Show(errorMsg, GetMessageText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatusText(GetTranslation("LoadFailed"));
            }
            finally
            {
                ShowProgress(false);
                await Task.Delay(0);
                SetStatusText(GetTranslation("Ready"));
                btnStop.Enabled = false;
                UpdateButtonState();
            }
        }

        private void SelectTreeNodeByPath(string path)
        {
            foreach (TreeNode node in treeView1.Nodes)
            {
                var found = FindNodeByPath(node, path);
                if (found != null) { treeView1.SelectedNode = found; found.EnsureVisible(); break; }
            }
        }

        private TreeNode FindNodeByPath(TreeNode node, string path)
        {
            if (node.Tag != null && node.Tag.ToString() == path) return node;
            foreach (TreeNode child in node.Nodes)
            {
                var found = FindNodeByPath(child, path);
                if (found != null) return found;
            }
            return null;
        }

        private void UpdateButtonState()
        {
            btnBack.Enabled = backStack.Count > 0;
            btnForward.Enabled = forwardStack.Count > 0;
        }

        private async void EnterFolder(string folderPath)
        {
            if (!string.IsNullOrEmpty(currentPath) && currentPath != folderPath)
            {
                backStack.Push(currentPath);
                forwardStack.Clear();
            }
            await NavigateToPathAsync(folderPath);
            UpdateButtonState();
        }

        private void LoadDrives()
        {
            treeView1.Nodes.Clear();
            treeImageList.Images.Clear();
            // 添加“收藏夹”节点
            TreeNode favoritesNode = new TreeNode(IsEnglish() ? "Favorites" : "收藏夹");
            favoritesNode.Tag = FAVORITES_TAG;
            try
            {
                var favPath = Environment.GetFolderPath(Environment.SpecialFolder.Favorites);
                var icon = FileIconHelper.GetFileIcon(favPath, false);
                if (icon != null)
                {
                    string keyf = "favorites";
                    if (!treeImageList.Images.ContainsKey(keyf))
                        treeImageList.Images.Add(keyf, icon.ToBitmap());
                    favoritesNode.ImageKey = keyf;
                    favoritesNode.SelectedImageKey = keyf;
                }
            }
            catch { }
            treeView1.Nodes.Add(favoritesNode);

            // 添加“此电脑”节点
            TreeNode thisPCNode = new TreeNode(IsEnglish() ? "This PC" : "此电脑");
            thisPCNode.Tag = THIS_PC_TAG;
            // 获取“此电脑”图标（用文件夹图标代替）
            try
            {
                var icon = FileIconHelper.GetFolderIcon();
                if (icon != null)
                {
                    string key = "thispc";
                    if (!treeImageList.Images.ContainsKey(key))
                        treeImageList.Images.Add(key, icon);
                    thisPCNode.ImageKey = key;
                    thisPCNode.SelectedImageKey = key;
                }
            }
            catch { }
            treeView1.Nodes.Add(thisPCNode);

            // 原有驱动器节点
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.Name;
                node.Nodes.Add("...");
                try
                {
                    var icon = FileIconHelper.GetFolderIcon();
                    if (icon != null)
                    {
                        string key = "drive_" + drive.Name;
                        if (!treeImageList.Images.ContainsKey(key))
                            treeImageList.Images.Add(key, icon);
                        node.ImageKey = key;
                        node.SelectedImageKey = key;
                    }
                }
                catch { }
                treeView1.Nodes.Add(node);
            }
        }

        private async void TreeView1_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "...")
            {
                e.Node.Nodes.Clear();
                string path = e.Node.Tag.ToString();
                SetStatusText(GetTranslation("LoadingSubfolders"));
                ShowProgress(true);
                try
                {
                    string[] dirs = await Task.Run(() => Directory.GetDirectories(path));
                    int total = dirs.Length;
                    int cur = 0;
                    foreach (string dir in dirs)
                    {
                        string name = Path.GetFileName(dir);
                        if (string.IsNullOrEmpty(name)) name = dir;
                        TreeNode sub = new TreeNode(name);
                        sub.Tag = dir;
                        sub.Nodes.Add("...");
                        try
                        {
                            var icon = FileIconHelper.GetFolderIcon();
                            if (icon != null)
                            {
                                string key = "folder_" + dir.GetHashCode();
                                if (!treeImageList.Images.ContainsKey(key))
                                    treeImageList.Images.Add(key, icon);
                                sub.ImageKey = key;
                                sub.SelectedImageKey = key;
                            }
                        }
                        catch { }
                        e.Node.Nodes.Add(sub);
                        SetProgressValue(++cur, total);
                    }
                    SetStatusText(GetTranslation("LoadingSubfoldersComplete", total));
                }
                catch (Exception ex)
                {
                    string errorMsg = IsEnglish() ? $"Cannot access folder: {ex.Message}" : $"无法访问文件夹：{ex.Message}";
                    MessageBox.Show(errorMsg, GetMessageText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { ShowProgress(false); await Task.Delay(1500); SetStatusText(GetTranslation("Ready")); }
            }
        }

        private void TreeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag != null && e.Node.Tag.ToString() == FAVORITES_TAG)
            {
                // 显示收藏夹列表到主视图
                try { FavoritesManager.Load(); } catch { }

                listView1.BeginUpdate();
                try
                {
                    listView1.Items.Clear();
                    smallImageList.Images.Clear();
                    largeImageList.Images.Clear();

                    foreach (string favPath in FavoritesManager.Favorites)
                    {
                        if (string.IsNullOrEmpty(favPath)) continue;
                        string name = Path.GetFileName(favPath);
                        if (string.IsNullOrEmpty(name)) name = favPath;
                        var item = new ListViewItem(name);
                        item.Tag = favPath;
                        if (Directory.Exists(favPath))
                        {
                            item.SubItems.Add(IsEnglish() ? "Folder" : "文件夹");
                            item.SubItems.Add("");
                            item.SubItems.Add("");
                        }
                        else if (File.Exists(favPath))
                        {
                            var info = new FileInfo(favPath);
                            string ext = info.Extension.ToUpper().TrimStart('.');
                            item.SubItems.Add(info.LastWriteTime.ToString());
                            item.SubItems.Add(string.IsNullOrEmpty(ext) ? (IsEnglish() ? "file" : "文件") : $"{ext} {(IsEnglish() ? "file" : "文件")}");
                            item.SubItems.Add(FormatSize(info.Length));
                        }
                        else
                        {
                            item.SubItems.Add("");
                            item.SubItems.Add("");
                            item.SubItems.Add("");
                        }
                        listView1.Items.Add(item);
                    }

                    if (listView1.View == View.Details) AdjustColumnWidths();
                    UpdateCountLabel();
                    SetStatusText(IsEnglish() ? "Favorites" : "收藏夹");
                }
                finally
                {
                    listView1.EndUpdate();
                }
                return;
            }
            if (e.Node.Tag != null && e.Node.Tag.ToString() == THIS_PC_TAG)
            {
                LoadThisPC();
                return;
            }
            // 原有文件夹处理
            string path = e.Node.Tag.ToString();
            EnterFolder(path);
        }

        private void ListView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;
            string tag = listView1.SelectedItems[0].Tag.ToString();
            if (Directory.Exists(tag)) EnterFolder(tag);
            else if (File.Exists(tag)) OpenFileWith(tag);
        }

        private void TxtPath_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (Directory.Exists(textPath.Text)) EnterFolder(textPath.Text);
                else MessageBox.Show(GetMessageText("PathNotExist"), GetMessageText("InfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            AdjustColumnWidths();
            CheckEasterEgg();
        }

        private void Form1_ResizeEnd(object sender, EventArgs e)
        {
            AdjustColumnWidths();
        }

        private void AdjustColumnWidths()
        {
            if (listView1.Columns.Count == 0) return;
            int w = listView1.Width - 25;
            if (w < 100) return;
            listView1.Columns[0].Width = (int)(w * 0.45);
            listView1.Columns[1].Width = (int)(w * 0.25);
            listView1.Columns[2].Width = (int)(w * 0.15);
            listView1.Columns[3].Width = (int)(w * 0.15);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C && listView1.SelectedItems.Count > 0) { MenuItemCopy_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.X && listView1.SelectedItems.Count > 0) { MenuItemCut_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.V) { MenuItemPaste_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Delete && listView1.SelectedItems.Count > 0) { MenuItemDelete_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.F2 && listView1.SelectedItems.Count > 0) { MenuItemRename_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Enter && listView1.SelectedItems.Count > 0) { MenuItemOpen_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.Alt && e.KeyCode == Keys.Enter && listView1.SelectedItems.Count > 0) { MenuItemProperties_Click(null, null); e.SuppressKeyPress = true; }
            else if (e.Control && e.Shift && e.KeyCode == Keys.N) { MenuItemNewFolder_Click(null, null); e.SuppressKeyPress = true; }
        }

        private void CheckEasterEgg()
        {
            if (this.WindowState == FormWindowState.Minimized) return;
            if (easterEggTriggered) return;
            if (this.Height < 40)
            {
                easterEggTriggered = true;
                string title = IsEnglish() ? "Fatal Error" : "严重错误";
                string msg;
                if (IsEnglish())
                {
                    msg = "The application performed an illegal operation and will be closed.\n\n" +
                          "Error code: 0xE8000005\n" +
                          "Address: 0x00000000\n\n" +
                          "Please restart the program.";
                }
                else
                {
                    msg = "应用程序执行了非法操作，即将关闭。\n\n" +
                          "错误代码：0xE8000005\n" +
                          "位置：0x00000000\n\n" +
                          "请重新启动程序。";
                }
                MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void ContextMenuListView_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool hasSelection = listView1.SelectedItems.Count > 0;
            bool isFile = hasSelection && File.Exists(listView1.SelectedItems[0].Tag?.ToString());
            menuItemCut.Enabled = hasSelection;
            menuItemCopy.Enabled = hasSelection;
            menuItemDelete.Enabled = hasSelection;
            menuItemRename.Enabled = hasSelection;
            menuItemOpen.Enabled = hasSelection;
            menuItemOpenWith.Enabled = isFile;
            menuItemProperties.Enabled = hasSelection;
            menuItemPaste.Enabled = clipboardPaths.Count > 0 || Clipboard.ContainsFileDropList();
            // 收藏夹相关菜单项
            try
            {
                string selPath = hasSelection ? listView1.SelectedItems[0].Tag?.ToString() : null;
                bool inFavorites = !string.IsNullOrEmpty(selPath) && FavoritesManager.Contains(selPath);
                menuItemAddToFavorites.Enabled = hasSelection && !inFavorites;
                // 只有在显示收藏夹内容时允许移出
                bool viewingFavorites = treeView1.SelectedNode != null && treeView1.SelectedNode.Tag != null && treeView1.SelectedNode.Tag.ToString() == FAVORITES_TAG;
                menuItemRemoveFromFavorites.Enabled = hasSelection && viewingFavorites && inFavorites;
            }
            catch { menuItemAddToFavorites.Enabled = false; menuItemRemoveFromFavorites.Enabled = false; }
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void splitContainerHorizontal_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void splitContainerHorizontal_SplitterMoved_1(object sender, SplitterEventArgs e)
        {

        }

        private void AboutMenuItem_Click(object sender, EventArgs e)
        {
            using (var aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog();
            }
        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {

        }
    }
}
