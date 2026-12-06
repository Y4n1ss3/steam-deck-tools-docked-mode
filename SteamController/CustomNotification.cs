using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SteamController
{
    /// <summary>
    /// Small borderless popup shown in the bottom-right corner, auto-fading after a short delay.
    /// Used instead of Windows toast notifications / tray balloon tips.
    /// </summary>
    internal sealed class CustomNotification : Form
    {
        private const int DisplayMs = 2200;
        private const int FadeStepMs = 40;
        private const double FadeStep = 0.08;

        private readonly System.Windows.Forms.Timer displayTimer = new System.Windows.Forms.Timer { Interval = DisplayMs };
        private readonly System.Windows.Forms.Timer fadeTimer = new System.Windows.Forms.Timer { Interval = FadeStepMs };

        private static CustomNotification? current;

        private CustomNotification(string title, string message)
        {
            bool dark = CommonHelpers.WindowsDarkMode.IsDarkModeEnabled;
            Color back = dark ? Color.FromArgb(32, 32, 32) : Color.FromArgb(245, 245, 245);
            Color fore = dark ? Color.White : Color.Black;
            Color accent = dark ? Color.FromArgb(90, 90, 90) : Color.FromArgb(200, 200, 200);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = back;
            Opacity = 0;
            AutoScaleMode = AutoScaleMode.Font;

            var titleLabel = new Label
            {
                Text = title,
                ForeColor = fore,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 10)
            };

            var messageLabel = new Label
            {
                Text = message,
                ForeColor = fore,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(14, 32)
            };

            Controls.Add(titleLabel);
            Controls.Add(messageLabel);

            int width = Math.Max(titleLabel.PreferredWidth, messageLabel.PreferredWidth) + 28;
            int height = 58;
            Size = new Size(Math.Max(width, 180), height);

            Paint += (s, e) =>
            {
                using var pen = new Pen(accent);
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            };

            var workArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
            Location = new Point(workArea.Right - Size.Width - 16, workArea.Bottom - Size.Height - 16);

            displayTimer.Tick += (s, e) => { displayTimer.Stop(); fadeTimer.Start(); };
            fadeTimer.Tick += (s, e) =>
            {
                Opacity -= FadeStep;
                if (Opacity <= 0)
                {
                    fadeTimer.Stop();
                    Close();
                }
            };
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_NOACTIVATE = 0x08000000;
                const int WS_EX_TOOLWINDOW = 0x00000080;
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FadeIn();
            displayTimer.Start();
        }

        private void FadeIn()
        {
            var fadeInTimer = new System.Windows.Forms.Timer { Interval = FadeStepMs };
            fadeInTimer.Tick += (s, e) =>
            {
                Opacity += FadeStep * 2;
                if (Opacity >= 1)
                {
                    Opacity = 1;
                    fadeInTimer.Stop();
                    fadeInTimer.Dispose();
                }
            };
            fadeInTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                displayTimer.Dispose();
                fadeTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        public static void Show(string title, string message)
        {
            try
            {
                current?.Close();
                current = new CustomNotification(title, message);
                current.FormClosed += (s, e) => { if (current == s) current = null; };
                current.Show();
            }
            catch (Exception ex)
            {
                CommonHelpers.Log.TraceException("CustomNotification", ex);
            }
        }
    }
}
