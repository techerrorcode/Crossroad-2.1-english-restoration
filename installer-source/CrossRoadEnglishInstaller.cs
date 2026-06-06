using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

using System.IO.Compression;

using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("CrossRoad 2.1")]
[assembly: System.Reflection.AssemblyDescription("CrossRoad 2.1 English Restoration Installer")]
[assembly: System.Reflection.AssemblyCompany("TechErrorCode")]
[assembly: System.Reflection.AssemblyProduct("CrossRoad 2.1 English Restoration")]
[assembly: System.Reflection.AssemblyCopyright("English restoration by TechErrorCode")]

namespace CrossRoadEnglishInstaller
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm());
        }
    }

    internal sealed class CopyItem
    {
        public string Source;
        public string Destination;
        public string Kind;
    }

    internal sealed class InstallRequest
    {
        public string SourceRoot;
        public string TargetRoot;
        public string PayloadRoot;
        public List<CopyItem> Items;
    }

    internal sealed class InstallResult
    {
        public string TargetRoot;
        public string SourceRoot;
        public int BaseFilesCopied;
        public int PayloadFilesCopied;
        public string BackupRoot;
    }

    public sealed class InstallerForm : Form
    {
        private static readonly string[] BaseRuntimeFiles = new[]
        {
            "Arcanum.exe",
            "arcanum1.dat",
            "arcanum2.dat",
            "arcanum3.dat",
            "Arcanum4.dat",
            "tig.dat",
            "binkw32.dll",
            "mm_won.dll",
            "Mss32.dll",
            "Mssv12.asi",
            "Mssv24.asi",
            "Mssv29.asi",
            "Mp3dec.asi",
            "SierraPt.dll",
            "ddraw.dll",
            "DDrawCompat.ini",
            Path.Combine("Documents", "portrait.txt"),
            Path.Combine("data", "Players", "eh.txt"),
            Path.Combine("data", "proto", "028483 - 6724 Real Stillwater Giant Bunny.pro"),
            Path.Combine("modules", "Arcanum.PATCH0"),
            Path.Combine("modules", "Arcanum.dat"),
            Path.Combine("modules", "Vormantown.dat")
        };

        private static readonly string[] BaseRuntimeDirectories = new[]
        {
            Path.Combine("modules", "Arcanum", "movies"),
            Path.Combine("modules", "Arcanum", "sound", "music")
        };

        private static readonly string[] CriticalRuntimeFiles = new[]
        {
            "Arcanum.exe",
            "arcanum1.dat",
            "arcanum2.dat",
            "arcanum3.dat"
        };

        private static readonly string[] CriticalRuntimeDirectories = new[]
        {
            Path.Combine("modules", "Arcanum", "movies"),
            Path.Combine("modules", "Arcanum", "sound", "music")
        };

        private readonly TextBox sourceBox;
        private readonly TextBox targetBox;
        private readonly Label statusLabel;
        private readonly Label percentLabel;
        private readonly ProgressBar progress;
        private readonly Button installButton;
        private readonly Button browseSourceButton;
        private readonly Button browseTargetButton;
        private readonly Label stepTarget;
        private readonly Label stepCopy;
        private readonly Label stepDone;
        private readonly BackgroundWorker worker;
        private readonly string packageRoot;
        private readonly string payloadRoot;

        public InstallerForm()
        {
            packageRoot = AppDomain.CurrentDomain.BaseDirectory;
            payloadRoot = PreparePayloadRoot(packageRoot);

            Text = "CrossRoad 2.1 English Restoration";
            Icon = LoadWindowIcon();
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(840, 560);
            BackColor = ColorTranslator.FromHtml("#0C0D0C");
            BackgroundImage = LoadSkin();
            BackgroundImageLayout = ImageLayout.Stretch;

            var header = new GradientPanel
            {
                Bounds = new Rectangle(0, 0, 840, 128),
                StartColor = ColorTranslator.FromHtml("#2A1D14"),
                EndColor = ColorTranslator.FromHtml("#0C0D0C"),
                BackColor = Color.Transparent
            };
            Controls.Add(header);
            var titlePlate = new TitlePlatePanel { Bounds = new Rectangle(24, 14, 500, 104) };
            header.Controls.Add(titlePlate);
            titlePlate.Controls.Add(NewLabel("CrossRoad 2.1", 26, 10, 410, 38, 24, "#FFE39A", true, "Georgia"));
            titlePlate.Controls.Add(NewLabel("English Restoration", 30, 51, 400, 24, 11, "#F3DEC0", false, "Segoe UI"));
            titlePlate.Controls.Add(NewLabel("by TechErrorCode", 30, 76, 410, 20, 9, "#EAD093", false, "Segoe UI"));
            var badge = new BadgePanel { Bounds = new Rectangle(682, 26, 126, 34) };
            badge.Controls.Add(NewLabel("Public Beta", 0, 7, 126, 18, 8, "#241407", true, "Segoe UI", ContentAlignment.MiddleCenter));
            header.Controls.Add(badge);

            var left = NewPanel(42, 150, 190, 386, "#20170F");
            Controls.Add(left);
            left.Controls.Add(NewLabel("Package", 22, 20, 190, 22, 10, "#D39A2E", true));
            left.Controls.Add(NewLabel("CrossRoad content included.", 22, 54, 206, 24, 9, "#E7E2D4", false));
            left.Controls.Add(NewLabel("Uses your own Arcanum install.", 22, 82, 206, 42, 9, "#AEB8C2", false));
            left.Controls.Add(NewLabel("1  Detect Arcanum", 22, 154, 205, 24, 9, "#E7E2D4", true));
            stepTarget = NewLabel("2  Choose CrossRoad folder", 22, 186, 205, 24, 9, "#AEB8C2", false);
            stepCopy = NewLabel("3  Copy runtime and overlay", 22, 218, 205, 24, 9, "#AEB8C2", false);
            stepDone = NewLabel("4  Ready to launch", 22, 250, 205, 24, 9, "#AEB8C2", false);
            left.Controls.Add(stepTarget);
            left.Controls.Add(stepCopy);
            left.Controls.Add(stepDone);
            left.Controls.Add(NewLabel("After install, run the CrossRoad launcher. Select CrossRoad from Options / Settings before New Journey.", 22, 300, 226, 58, 8, "#DCC284", false, "Segoe UI"));

            var main = NewPanel(232, 150, 558, 386, "#3A2D21");
            Controls.Add(main);
            main.Controls.Add(NewLabel("Install Settings", 24, 20, 260, 30, 15, "#F6CB6B", true, "Georgia"));
            main.Controls.Add(NewLabel("Arcanum install folder", 26, 66, 220, 20, 9, "#E6D4AA", true));

            var detected = FindArcanumInstall();
            sourceBox = new TextBox
            {
                Text = detected ?? string.Empty,
                Bounds = new Rectangle(26, 88, 326, 26),
                Font = new Font("Segoe UI", 9f)
            };
            main.Controls.Add(sourceBox);
            browseSourceButton = NewButton("Browse", 362, 86, 88, 30, "#62411D", "#FFE9B2");
            browseSourceButton.Click += delegate { BrowseForFolder(sourceBox, "Choose your Arcanum install folder."); };
            main.Controls.Add(browseSourceButton);

            main.Controls.Add(NewLabel("CrossRoad install folder", 26, 132, 220, 20, 9, "#E6D4AA", true));
            var defaultTarget = detected != null
                ? Path.Combine(Directory.GetParent(detected).FullName, "CrossRoad 2.1 English")
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Games", "CrossRoad 2.1 English");
            targetBox = new TextBox
            {
                Text = defaultTarget,
                Bounds = new Rectangle(26, 154, 326, 26),
                Font = new Font("Segoe UI", 9f)
            };
            main.Controls.Add(targetBox);
            browseTargetButton = NewButton("Browse", 362, 152, 88, 30, "#62411D", "#FFE9B2");
            browseTargetButton.Click += delegate { BrowseForFolder(targetBox, "Choose where CrossRoad English should be installed."); };
            main.Controls.Add(browseTargetButton);

            statusLabel = NewLabel("Ready.", 26, 210, 306, 22, 9, "#E6D4AA", false);
            main.Controls.Add(statusLabel);
            percentLabel = NewLabel("0%", 368, 204, 82, 34, 16, "#F6CB6B", true);
            percentLabel.TextAlign = ContentAlignment.MiddleRight;
            main.Controls.Add(percentLabel);
            progress = new ProgressBar { Bounds = new Rectangle(26, 246, 438, 22), Minimum = 0, Maximum = 100, Value = 0 };
            main.Controls.Add(progress);

            var actionRow = new ActionRowPanel { Bounds = new Rectangle(24, 310, 500, 62) };
            main.Controls.Add(actionRow);
            installButton = NewButton("Install CrossRoad", 0, 0, 220, 46, "#A86B2E", "#FFE9B2");
            installButton.Click += StartInstall;
            actionRow.Controls.Add(installButton);
            LayoutPrimaryButton(actionRow, installButton);
            actionRow.Resize += (sender, args) => LayoutPrimaryButton(actionRow, installButton);

            worker = new BackgroundWorker { WorkerReportsProgress = true };
            worker.DoWork += WorkerDoWork;
            worker.ProgressChanged += WorkerProgressChanged;
            worker.RunWorkerCompleted += WorkerCompleted;
        }

        private void BrowseForFolder(TextBox box, string description)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = description;
                if (!string.IsNullOrWhiteSpace(box.Text) && Directory.Exists(box.Text)) dialog.SelectedPath = box.Text;
                if (dialog.ShowDialog(this) == DialogResult.OK) box.Text = dialog.SelectedPath;
            }
        }

        private void StartInstall(object sender, EventArgs e)
        {
            try
            {
                if (!Directory.Exists(payloadRoot)) throw new InvalidOperationException("The payload folder is missing. Extract the full zip before running the installer.");

                var source = Path.GetFullPath(sourceBox.Text.Trim());
                var target = Path.GetFullPath(targetBox.Text.Trim());
                if (!TestArcanumRoot(source)) throw new InvalidOperationException("Choose a valid Arcanum install folder containing Arcanum.exe and arcanum1.dat.");
                if (string.Equals(source.TrimEnd('\\'), target.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Choose a separate CrossRoad folder. This installer does not overwrite your source Arcanum install.");

                var missing = CriticalRuntimeFiles.Where(file => !File.Exists(Path.Combine(source, file))).ToArray();
                if (missing.Length > 0) throw new InvalidOperationException("The selected Arcanum install is missing required files: " + string.Join(", ", missing));
                var missingDirectories = CriticalRuntimeDirectories.Where(directory => !Directory.Exists(Path.Combine(source, directory))).ToArray();
                if (missingDirectories.Length > 0) throw new InvalidOperationException("The selected Arcanum install is missing required folders: " + string.Join(", ", missingDirectories));

                var items = new List<CopyItem>();
                foreach (var relative in BaseRuntimeFiles)
                {
                    var sourcePath = Path.Combine(source, relative);
                    if (File.Exists(sourcePath))
                    {
                        items.Add(new CopyItem { Source = sourcePath, Destination = Path.Combine(target, relative), Kind = "base" });
                    }
                }
                foreach (var relativeDirectory in BaseRuntimeDirectories)
                {
                    var sourceDirectory = Path.Combine(source, relativeDirectory);
                    if (!Directory.Exists(sourceDirectory)) continue;
                    foreach (var sourcePath in Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories))
                    {
                        var relativeFile = sourcePath.Substring(sourceDirectory.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                        var destinationRelative = Path.Combine(relativeDirectory, relativeFile);
                        items.Add(new CopyItem { Source = sourcePath, Destination = Path.Combine(target, destinationRelative), Kind = "base" });
                    }
                }

                foreach (var file in Directory.GetFiles(payloadRoot, "*", SearchOption.AllDirectories))
                {
                    var relative = file.Substring(payloadRoot.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    items.Add(new CopyItem { Source = file, Destination = Path.Combine(target, relative), Kind = "crossroad" });
                }

                var crossRoadModule = Path.Combine(payloadRoot, "modules", "CrossRoad.dat");
                if (!File.Exists(crossRoadModule)) throw new InvalidOperationException("The payload is missing modules\\CrossRoad.dat. Extract the full zip before running the installer.");

                installButton.Enabled = false;
                browseSourceButton.Enabled = false;
                browseTargetButton.Enabled = false;
                stepTarget.ForeColor = ColorTranslator.FromHtml("#E7E2D4");
                stepCopy.ForeColor = ColorTranslator.FromHtml("#E7E2D4");
                statusLabel.Text = "Preparing install...";
                progress.Value = 0;
                percentLabel.Text = "0%";
                worker.RunWorkerAsync(new InstallRequest { SourceRoot = source, TargetRoot = target, PayloadRoot = payloadRoot, Items = items });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "CrossRoad English Installer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WorkerDoWork(object sender, DoWorkEventArgs e)
        {
            var request = (InstallRequest)e.Argument;
            Directory.CreateDirectory(request.TargetRoot);
            var backupRoot = Path.Combine(request.TargetRoot, "_crossroad_backup_" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            var total = Math.Max(1, request.Items.Count);
            var copied = 0;
            var baseCopied = 0;
            var payloadCopied = 0;

            foreach (var item in request.Items)
            {
                CopyWithBackup(item.Source, item.Destination, request.TargetRoot, backupRoot);
                copied += 1;
                if (item.Kind == "base") baseCopied += 1; else payloadCopied += 1;
                var percent = Math.Max(0, Math.Min(100, (int)Math.Floor(copied * 100.0 / total)));
                var label = item.Kind == "base" ? "Copying base files from your Arcanum install..." : "Applying CrossRoad English package...";
                ((BackgroundWorker)sender).ReportProgress(percent, label);
            }

            var backupValue = Directory.Exists(backupRoot) ? backupRoot : null;
            var manifest = "{\r\n" +
                "  \"installedAt\": \"" + DateTime.Now.ToString("s") + "\",\r\n" +
                "  \"sourceArcanum\": \"" + JsonEscape(request.SourceRoot) + "\",\r\n" +
                "  \"target\": \"" + JsonEscape(request.TargetRoot) + "\",\r\n" +
                "  \"baseRuntimeFilesCopied\": " + baseCopied + ",\r\n" +
                "  \"crossRoadPayloadFilesCopied\": " + payloadCopied + ",\r\n" +
                "  \"backupFolder\": " + (backupValue == null ? "null" : "\"" + JsonEscape(backupValue) + "\"") + ",\r\n" +
                "  \"launch\": \"Run CrossRoad 2.1 English Restoration.exe, click Launch Arcanum.exe, then select CrossRoad from Options / Settings -> Module before New Journey.\"\r\n" +
                "}\r\n";
            File.WriteAllText(Path.Combine(request.TargetRoot, "crossroad-english-install-manifest.json"), manifest);
            e.Result = new InstallResult { TargetRoot = request.TargetRoot, SourceRoot = request.SourceRoot, BaseFilesCopied = baseCopied, PayloadFilesCopied = payloadCopied, BackupRoot = backupValue };
        }

        private void WorkerProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progress.Value = e.ProgressPercentage;
            percentLabel.Text = e.ProgressPercentage + "%";
            statusLabel.Text = Convert.ToString(e.UserState);
        }

        private void WorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            installButton.Enabled = true;
            browseSourceButton.Enabled = true;
            browseTargetButton.Enabled = true;
            if (e.Error != null)
            {
                statusLabel.Text = "Install failed.";
                MessageBox.Show(this, e.Error.Message, "CrossRoad English Installer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            progress.Value = 100;
            percentLabel.Text = "100%";
            statusLabel.Text = "Install complete.";
            stepDone.ForeColor = ColorTranslator.FromHtml("#D39A2E");
            var result = (InstallResult)e.Result;
            MessageBox.Show(this, "CrossRoad English was installed.\r\n\r\nRun CrossRoad 2.1 English Restoration.exe from the installed folder. At the Arcanum main menu, open Options / Settings, select CrossRoad as the module, return to the main menu, then start a New Journey.\r\n\r\n" + result.TargetRoot, "CrossRoad English Installer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private static void CopyWithBackup(string source, string destination, string targetRoot, string backupRoot)
        {
            if (File.Exists(destination))
            {
                var relative = destination.Substring(targetRoot.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var backupPath = Path.Combine(backupRoot, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(backupPath));
                File.Copy(destination, backupPath, true);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(source, destination, true);
        }

        private static bool TestArcanumRoot(string folder)
        {
            return !string.IsNullOrWhiteSpace(folder)
                && File.Exists(Path.Combine(folder, "Arcanum.exe"))
                && File.Exists(Path.Combine(folder, "arcanum1.dat"));
        }

        private static string FindArcanumInstall()
        {
            var candidates = new List<string>();
            ReadUninstallCandidates(candidates, Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"));
            ReadUninstallCandidates(candidates, Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"));
            ReadUninstallCandidates(candidates, Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"));

            var gog = Environment.GetEnvironmentVariable("GOGGALAXY_GAMES");
            AddIfNotEmpty(candidates, CombineSafe(gog, "Arcanum"));
            AddIfNotEmpty(candidates, CombineSafe(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"GOG Galaxy\Games\Arcanum"));
            AddIfNotEmpty(candidates, CombineSafe(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"GOG Galaxy\Games\Arcanum"));
            AddIfNotEmpty(candidates, CombineSafe(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Steam\steamapps\common\Arcanum"));
            AddIfNotEmpty(candidates, CombineSafe(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Steam\steamapps\common\Arcanum"));
            candidates.Add(@"C:\GOG Games\Arcanum");
            candidates.Add(@"C:\Games\Arcanum");

            foreach (var candidate in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    if (TestArcanumRoot(candidate)) return Path.GetFullPath(candidate);
                }
                catch
                {
                }
            }

            return null;
        }

        private static void ReadUninstallCandidates(List<string> candidates, RegistryKey root)
        {
            if (root == null) return;
            using (root)
            {
                foreach (var name in root.GetSubKeyNames())
                {
                    using (var key = root.OpenSubKey(name))
                    {
                        if (key == null) continue;
                        var display = Convert.ToString(key.GetValue("DisplayName"));
                        var install = Convert.ToString(key.GetValue("InstallLocation"));
                        if (!string.IsNullOrWhiteSpace(display) && display.IndexOf("Arcanum", StringComparison.OrdinalIgnoreCase) >= 0)
                            AddIfNotEmpty(candidates, install);
                    }
                }
            }
        }

        private static string CombineSafe(string first, string second)
        {
            if (string.IsNullOrWhiteSpace(first)) return null;
            return Path.Combine(first, second);
        }

        private static void AddIfNotEmpty(List<string> list, string value)
        {
            if (!string.IsNullOrWhiteSpace(value)) list.Add(value);
        }

        private static string JsonEscape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static Label NewLabel(string text, int x, int y, int width, int height, int size, string color, bool bold)
        {
            return NewLabel(text, x, y, width, height, size, color, bold, "Segoe UI", ContentAlignment.TopLeft);
        }

        private static Label NewLabel(string text, int x, int y, int width, int height, int size, string color, bool bold, string family)
        {
            return NewLabel(text, x, y, width, height, size, color, bold, family, ContentAlignment.TopLeft);
        }

        private static Label NewLabel(string text, int x, int y, int width, int height, int size, string color, bool bold, string family, ContentAlignment align)
        {
            return new Label
            {
                Text = text,
                Bounds = new Rectangle(x, y, width, height),
                Font = new Font(family, size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml(color),
                BackColor = Color.Transparent,
                TextAlign = align
            };
        }

        private static string PreparePayloadRoot(string root)
        {
            var externalPayload = Path.Combine(root, "payload");
            if (Directory.Exists(externalPayload)) return externalPayload;

            var tempPayload = Path.Combine(Path.GetTempPath(), "CrossRoadEnglishInstaller", "RC17", "payload");
            var marker = Path.Combine(tempPayload, "modules", "CrossRoad.dat");
            if (File.Exists(marker)) return tempPayload;

            if (Directory.Exists(tempPayload)) Directory.Delete(tempPayload, true);
            Directory.CreateDirectory(tempPayload);
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("CrossRoadEnglishInstaller.payload.zip"))
            {
                if (stream == null) throw new InvalidOperationException("The embedded CrossRoad payload is missing. Re-download the full installer.");
                using (var archive = new ZipArchive(stream))
                {
                    archive.ExtractToDirectory(tempPayload);
                }
            }
            return tempPayload;
        }

        private static Icon LoadWindowIcon()
        {
            try { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { return null; }
        }

        private Image LoadSkin()
        {
            var imagePath = Path.Combine(packageRoot, "branding", "backgrounds", "crossroad-steampunk-installer-background.png");
            if (!File.Exists(imagePath))
            {
                var embedded = Assembly.GetExecutingAssembly().GetManifestResourceStream("CrossRoadEnglishInstaller.background.png");
                if (embedded == null) return null;
                var memory = new MemoryStream();
                embedded.CopyTo(memory);
                memory.Position = 0;
                return Image.FromStream(memory);
            }
            using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                return Image.FromStream(stream);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var border = new Pen(ColorTranslator.FromHtml("#CA974A"), 3))
            using (var inner = new Pen(ColorTranslator.FromHtml("#50301C"), 1))
            using (var rivet = new SolidBrush(ColorTranslator.FromHtml("#8C5225")))
            {
                e.Graphics.DrawRectangle(border, 12, 12, ClientSize.Width - 24, ClientSize.Height - 24);
                e.Graphics.DrawRectangle(inner, 20, 20, ClientSize.Width - 40, ClientSize.Height - 40);
                for (int x = 30; x <= ClientSize.Width - 30; x += 48)
                {
                    e.Graphics.FillEllipse(rivet, x - 4, 22, 8, 8);
                    e.Graphics.FillEllipse(rivet, x - 4, ClientSize.Height - 30, 8, 8);
                }
            }
        }

        private static void LayoutPrimaryButton(Control row, Button primary)
        {
            const int height = 46;
            var primaryWidth = Math.Max(190, Math.Min(240, row.ClientSize.Width - 24));
            var start = Math.Max(0, (row.ClientSize.Width - primaryWidth) / 2);
            var y = Math.Max(0, (row.ClientSize.Height - height) / 2);
            primary.Bounds = new Rectangle(start, y, primaryWidth, height);
        }

        private static Panel NewPanel(int x, int y, int width, int height, string color)
        {
            return new FramedPanel { Bounds = new Rectangle(x, y, width, height), BackColor = Color.Transparent };
        }

        private static Button NewButton(string text, int x, int y, int width, int height, string back, string fore)
        {
            var button = new Button
            {
                Text = text,
                Bounds = new Rectangle(x, y, width, height),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml(back),
                ForeColor = ColorTranslator.FromHtml(fore),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 2;
            button.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#CA974A");
            button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#7C5023");
            button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#4B2D15");
            return button;
        }
    }

    internal sealed class GradientPanel : Panel
    {
        public Color StartColor { get; set; }
        public Color EndColor { get; set; }

        public GradientPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }
    }

    internal sealed class FramedPanel : Panel
    {
        public FramedPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            using (var border = new Pen(Color.FromArgb(140, 202, 151, 74), 1))
            using (var inner = new Pen(Color.FromArgb(90, 80, 48, 28), 1))
            using (var rivet = new SolidBrush(Color.FromArgb(130, 140, 82, 37)))
            {
                e.Graphics.DrawRectangle(border, rect);
                e.Graphics.DrawRectangle(inner, 7, 7, Width - 15, Height - 15);
                e.Graphics.FillEllipse(rivet, 12, 12, 8, 8);
                e.Graphics.FillEllipse(rivet, Width - 22, 12, 8, 8);
                e.Graphics.FillEllipse(rivet, 12, Height - 22, 8, 8);
                e.Graphics.FillEllipse(rivet, Width - 22, Height - 22, 8, 8);
            }
            base.OnPaint(e);
        }
    }

    internal sealed class TitlePlatePanel : Panel
    {
        public TitlePlatePanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            using (var path = RoundedRect(rect, 8))
            using (var fill = new SolidBrush(Color.FromArgb(218, 19, 14, 10)))
            using (var border = new Pen(Color.FromArgb(210, 202, 151, 74), 1))
            using (var inner = new Pen(Color.FromArgb(135, 101, 61, 29), 1))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
                e.Graphics.DrawRectangle(inner, 8, 8, Width - 17, Height - 17);
            }
            base.OnPaint(e);
        }

        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            var diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal sealed class BadgePanel : Panel
    {
        public BadgePanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            using (var fill = new LinearGradientBrush(rect, Color.FromArgb(246, 203, 107), Color.FromArgb(179, 108, 43), 90f))
            using (var border = new Pen(Color.FromArgb(75, 41, 18), 2))
            using (var highlight = new Pen(Color.FromArgb(255, 239, 183), 1))
            {
                e.Graphics.FillRectangle(fill, rect);
                e.Graphics.DrawRectangle(border, rect);
                e.Graphics.DrawLine(highlight, 2, 2, Width - 3, 2);
            }
            base.OnPaint(e);
        }
    }

    internal sealed class ActionRowPanel : Panel
    {
        public ActionRowPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
    }
}



