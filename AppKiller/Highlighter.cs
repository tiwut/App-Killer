using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;

namespace AppKiller
{
    public class Highlighter : Window
    {
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int GWL_EXSTYLE = -20;

        public Highlighter()
        {
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = System.Windows.Media.Brushes.Transparent;
            this.Topmost = true;
            this.ShowActivated = false;
            this.ShowInTaskbar = false;

            Border border = new Border
            {
                BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 255, 0, 0)),
                BorderThickness = new Thickness(5),
                Background = System.Windows.Media.Brushes.Transparent
            };
            this.Content = border;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT);
        }

        public void HighlightWindow(WindowHelper.RECT rect)
        {
            this.Left = rect.Left;
            this.Top = rect.Top;
            this.Width = Math.Max(0, rect.Right - rect.Left);
            this.Height = Math.Max(0, rect.Bottom - rect.Top);

            if (!this.IsVisible)
            {
                this.Show();
            }
        }

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);
    }
}
