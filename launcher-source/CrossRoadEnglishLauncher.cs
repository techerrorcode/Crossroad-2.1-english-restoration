
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("CrossRoad 2.1")]
[assembly: AssemblyDescription("CrossRoad 2.1 English Restoration Launcher")]
[assembly: AssemblyCompany("TechErrorCode")]
[assembly: AssemblyProduct("CrossRoad 2.1 English Restoration")]
[assembly: AssemblyCopyright("English restoration by TechErrorCode")]

namespace CrossRoadEnglishLauncher
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LauncherForm());
        }
    }

    internal sealed class LauncherForm : Form
    {
        private readonly Button launchButton;
        private readonly Button folderButton;
        private readonly Label statusLabel;
        private readonly string root;

        public LauncherForm()
        {
            root = AppDomain.CurrentDomain.BaseDirectory;
            Text = "CrossRoad 2.1 English Restoration";
            Icon = LoadWindowIcon();
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(760, 480);
            BackColor = Palette.BlackIron;
            BackgroundImage = LoadSkin();
            BackgroundImageLayout = ImageLayout.Stretch;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            var logo = new LogoPanel { Bounds = new Rectangle(28, 24, 86, 86) };
            Controls.Add(logo);

            Controls.Add(NewLabel("CrossRoad 2.1", 126, 24, 360, 38, 27, Palette.BrightGold, true, "Georgia"));
            Controls.Add(NewLabel("English Restoration", 130, 64, 360, 26, 12, Palette.WarmText, false, "Segoe UI"));
            Controls.Add(NewLabel("by TechErrorCode", 130, 90, 330, 22, 9, Palette.CreditGold, false, "Segoe UI"));

            var badge = new BadgePanel { Bounds = new Rectangle(610, 30, 112, 30) };
            badge.Controls.Add(NewLabel("Public Beta", 0, 5, 112, 18, 8, Color.FromArgb(45, 27, 16), true, "Segoe UI", ContentAlignment.MiddleCenter));
            Controls.Add(badge);

            var plate = new BrassPanel { Bounds = new Rectangle(34, 136, 692, 216), PanelBackColor = Palette.ParchmentDark };
            Controls.Add(plate);

            plate.Controls.Add(NewLabel("First launch", 28, 20, 220, 28, 15, Palette.BrightGold, true, "Georgia"));
            plate.Controls.Add(NewLabel("CrossRoad does not start automatically from New Journey.", 28, 58, 610, 24, 10, Palette.LightText, true, "Segoe UI"));
            plate.Controls.Add(NewLabel("1. Open Options / Settings from the Arcanum main menu.", 28, 92, 620, 22, 10, Palette.ParchmentText, false, "Segoe UI"));
            plate.Controls.Add(NewLabel("2. Change Module until CrossRoad is selected.", 28, 119, 620, 22, 10, Palette.ParchmentText, false, "Segoe UI"));
            plate.Controls.Add(NewLabel("3. Return to the main menu, then start a New Journey.", 28, 146, 620, 22, 10, Palette.ParchmentText, false, "Segoe UI"));
            plate.Controls.Add(NewLabel("Starting New Journey before selecting CrossRoad loads the normal crash-site module.", 28, 176, 632, 22, 9, Palette.WarningCopper, true, "Segoe UI"));

            launchButton = NewButton("Launch Arcanum.exe", 34, 378, 226, 48);
            launchButton.Click += LaunchButton_Click;
            Controls.Add(launchButton);

            folderButton = NewButton("Open Installed Folder", 282, 378, 226, 48);
            folderButton.Click += (sender, args) => Process.Start(new ProcessStartInfo { FileName = root, UseShellExecute = true });
            Controls.Add(folderButton);

            var closeButton = NewButton("Close", 530, 378, 196, 48);
            closeButton.Click += (sender, args) => Close();
            Controls.Add(closeButton);

            var statusPanel = new StatusPanel { Bounds = new Rectangle(34, 438, 692, 30) };
            statusLabel = NewLabel("", 14, 6, 664, 18, 9, Palette.MutedGold, false, "Segoe UI");
            statusPanel.Controls.Add(statusLabel);
            Controls.Add(statusPanel);

            CheckRuntime();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            DrawOuterFrame(e.Graphics, ClientRectangle);
            DrawGearAccent(e.Graphics, 640, 88, 54, 20);
            DrawGearAccent(e.Graphics, 700, 112, 30, 14);
            using (var pipe = new Pen(Color.FromArgb(82, 54, 30), 3))
            using (var pipeLight = new Pen(Color.FromArgb(176, 123, 57), 1))
            {
                e.Graphics.DrawLine(pipe, 34, 122, 726, 122);
                e.Graphics.DrawLine(pipeLight, 34, 121, 726, 121);
            }
        }

        private static void DrawOuterFrame(Graphics g, Rectangle bounds)
        {
            using (var border = new Pen(Palette.Brass, 3))
            using (var inner = new Pen(Palette.CopperDark, 1))
            using (var rivet = new SolidBrush(Palette.Copper))
            {
                g.DrawRectangle(border, 14, 14, bounds.Width - 28, bounds.Height - 28);
                g.DrawRectangle(inner, 20, 20, bounds.Width - 40, bounds.Height - 40);
                for (int x = 32; x <= bounds.Width - 32; x += 46)
                {
                    g.FillEllipse(rivet, x - 4, 22, 8, 8);
                    g.FillEllipse(rivet, x - 4, bounds.Height - 30, 8, 8);
                }
            }
        }

        private static void DrawGearAccent(Graphics g, float cx, float cy, float outer, float inner)
        {
            using (var pen = new Pen(Color.FromArgb(80, 189, 128, 55), 2))
            using (var brush = new SolidBrush(Color.FromArgb(32, 189, 128, 55)))
            {
                g.FillEllipse(brush, cx - outer, cy - outer, outer * 2, outer * 2);
                g.DrawEllipse(pen, cx - outer, cy - outer, outer * 2, outer * 2);
                g.DrawEllipse(pen, cx - inner, cy - inner, inner * 2, inner * 2);
                for (int i = 0; i < 12; i++)
                {
                    var a = i * Math.PI / 6;
                    g.DrawLine(pen, cx + (float)Math.Cos(a) * inner, cy + (float)Math.Sin(a) * inner, cx + (float)Math.Cos(a) * outer, cy + (float)Math.Sin(a) * outer);
                }
            }
        }

        private static Label NewLabel(string text, int x, int y, int width, int height, int size, Color color, bool bold, string family)
        {
            return NewLabel(text, x, y, width, height, size, color, bold, family, ContentAlignment.TopLeft);
        }

        private static Label NewLabel(string text, int x, int y, int width, int height, int size, Color color, bool bold, string family, ContentAlignment align)
        {
            return new Label
            {
                Text = text,
                Bounds = new Rectangle(x, y, width, height),
                ForeColor = color,
                BackColor = Color.Transparent,
                TextAlign = align,
                Font = new Font(family, size, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private static Button NewButton(string text, int x, int y, int width, int height)
        {
            var button = new Button
            {
                Text = text,
                Bounds = new Rectangle(x, y, width, height),
                FlatStyle = FlatStyle.Flat,
                BackColor = Palette.ButtonBack,
                ForeColor = Palette.ButtonText,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = Palette.Brass;
            button.FlatAppearance.BorderSize = 2;
            button.FlatAppearance.MouseOverBackColor = Palette.ButtonHover;
            button.FlatAppearance.MouseDownBackColor = Palette.ButtonDown;
            return button;
        }

        private void CheckRuntime()
        {
            var arcanum = Path.Combine(root, "Arcanum.exe");
            var module = Path.Combine(root, "modules", "CrossRoad.dat");
            if (!File.Exists(arcanum))
            {
                launchButton.Enabled = false;
                statusLabel.Text = "Arcanum.exe was not found beside this launcher. Run it from the installed CrossRoad folder.";
                return;
            }
            if (!File.Exists(module))
            {
                statusLabel.Text = "CrossRoad.dat was not found in modules. Reinstall the package before playing.";
                return;
            }
            statusLabel.Text = "Ready. After Arcanum opens, select CrossRoad from Options / Settings -> Module before New Journey.";
        }

        private void LaunchButton_Click(object sender, EventArgs e)
        {
            var arcanum = Path.Combine(root, "Arcanum.exe");
            if (!File.Exists(arcanum))
            {
                MessageBox.Show(this, "Arcanum.exe was not found beside this launcher. Run this launcher from the installed CrossRoad folder.", "CrossRoad Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = arcanum,
                WorkingDirectory = root,
                UseShellExecute = true
            });
            statusLabel.Text = "Arcanum launched. Select CrossRoad in Options / Settings before starting New Journey.";
        }

        private static Icon LoadWindowIcon()
        {
            try { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { return null; }
        }

        private Image LoadSkin()
        {
            var imagePath = Path.Combine(root, "branding", "backgrounds", "crossroad-steampunk-installer-background.png");
            if (!File.Exists(imagePath)) return null;
            using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                return Image.FromStream(stream);
            }
        }
    }

    internal static class Palette
    {
        public static readonly Color BlackIron = Color.FromArgb(12, 13, 12);
        public static readonly Color Brass = Color.FromArgb(202, 151, 74);
        public static readonly Color BrightGold = Color.FromArgb(246, 203, 107);
        public static readonly Color Copper = Color.FromArgb(140, 82, 37);
        public static readonly Color CopperDark = Color.FromArgb(80, 47, 28);
        public static readonly Color WarmText = Color.FromArgb(232, 214, 178);
        public static readonly Color MutedGold = Color.FromArgb(190, 160, 105);
        public static readonly Color CreditGold = Color.FromArgb(222, 194, 132);
        public static readonly Color LightText = Color.FromArgb(241, 231, 207);
        public static readonly Color ParchmentDark = Color.FromArgb(49, 39, 30);
        public static readonly Color ParchmentText = Color.FromArgb(230, 218, 192);
        public static readonly Color WarningCopper = Color.FromArgb(231, 148, 86);
        public static readonly Color ButtonBack = Color.FromArgb(100, 65, 29);
        public static readonly Color ButtonHover = Color.FromArgb(124, 80, 35);
        public static readonly Color ButtonDown = Color.FromArgb(75, 45, 21);
        public static readonly Color ButtonText = Color.FromArgb(255, 233, 178);
    }

    internal sealed class BrassPanel : Panel
    {
        public Color PanelBackColor { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            using (var fill = new SolidBrush(Color.FromArgb(142, 36, 27, 19)))
            using (var border = new Pen(Palette.Brass, 2))
            using (var inner = new Pen(Color.FromArgb(88, 56, 30), 1))
            using (var rivet = new SolidBrush(Palette.Copper))
            {
                e.Graphics.FillRectangle(fill, rect);
                e.Graphics.DrawRectangle(border, rect);
                e.Graphics.DrawRectangle(inner, 7, 7, Width - 15, Height - 15);
                e.Graphics.FillEllipse(rivet, 13, 13, 9, 9);
                e.Graphics.FillEllipse(rivet, Width - 24, 13, 9, 9);
                e.Graphics.FillEllipse(rivet, 13, Height - 24, 9, 9);
                e.Graphics.FillEllipse(rivet, Width - 24, Height - 24, 9, 9);
            }
            base.OnPaint(e);
        }
    }

    internal sealed class BadgePanel : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var fill = new LinearGradientBrush(ClientRectangle, Color.FromArgb(235, 177, 82), Color.FromArgb(143, 84, 33), 90f))
            using (var border = new Pen(Color.FromArgb(76, 42, 22), 1))
            {
                e.Graphics.FillRectangle(fill, ClientRectangle);
                e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            }
            base.OnPaint(e);
        }
    }

    internal sealed class StatusPanel : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            using (var fill = new SolidBrush(Color.FromArgb(35, 26, 19)))
            using (var border = new Pen(Color.FromArgb(122, 82, 40), 1))
            {
                e.Graphics.FillRectangle(fill, ClientRectangle);
                e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            }
            base.OnPaint(e);
        }
    }

    internal sealed class LogoPanel : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(4, 4, Width - 8, Height - 8);
            using (var bg = new LinearGradientBrush(rect, Color.FromArgb(40, 30, 22), Color.FromArgb(9, 10, 10), 90f))
            using (var ring = new Pen(Palette.Brass, 4))
            using (var road = new Pen(Color.FromArgb(202, 151, 74), 4))
            using (var textBrush = new SolidBrush(Palette.BrightGold))
            using (var font = new Font("Georgia", 26, FontStyle.Bold))
            {
                e.Graphics.FillEllipse(bg, rect);
                e.Graphics.DrawEllipse(ring, rect);
                road.StartCap = LineCap.Round;
                road.EndCap = LineCap.Round;
                e.Graphics.DrawLine(road, Width / 2, 20, Width / 2, Height - 20);
                e.Graphics.DrawLine(road, 20, Height / 2, Width - 20, Height / 2);
                var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("CR", font, textBrush, ClientRectangle, format);
            }
        }
    }
}
