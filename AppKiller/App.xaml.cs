using System;
using System.Diagnostics;
using System.Windows;
using Forms = System.Windows.Forms;

namespace AppKiller
{
    public partial class App : System.Windows.Application
    {
        private Forms.NotifyIcon? _notifyIcon;
        private bool _isSniperMode = false;
        private Highlighter? _highlighter;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            SetupTrayIcon();

            MouseHook.Start();
            KeyboardHook.Start();

            MouseHook.MouseMoved += MouseHook_MouseMoved;
            MouseHook.LeftClickDetected += MouseHook_LeftClickDetected;
            MouseHook.RightClickDetected += MouseHook_RightClickDetected;
            KeyboardHook.EscapePressed += KeyboardHook_EscapePressed;
        }

        private void SetupTrayIcon()
        {
            _notifyIcon = new Forms.NotifyIcon();
            string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule!.FileName;
            _notifyIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath) ?? System.Drawing.SystemIcons.Shield;
            _notifyIcon.Visible = true;
            _notifyIcon.Text = "App-Killer";
            _notifyIcon.MouseClick += (s, ev) =>
            {
                if (ev.Button == Forms.MouseButtons.Left)
                {
                    ActivateSniperMode();
                }
            };

            var contextMenu = new Forms.ContextMenuStrip();
            contextMenu.Items.Add("Sniper Mode", null, (s, ev) => ActivateSniperMode());
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("Exit", null, (s, ev) =>
            {
                System.Windows.Application.Current.Shutdown();
            });
            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void ActivateSniperMode()
        {
            if (_isSniperMode) return;

            _isSniperMode = true;
            MouseHook.SuppressLeftClick = true;

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                _highlighter = new Highlighter();
                _highlighter.Show();
            });
        }

        private void DeactivateSniperMode()
        {
            if (!_isSniperMode) return;

            _isSniperMode = false;
            MouseHook.SuppressLeftClick = false;

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (_highlighter != null)
                {
                    _highlighter.Close();
                    _highlighter = null;
                }
            });
        }

        private void MouseHook_MouseMoved(object? sender, MouseHook.Point p)
        {
            if (!_isSniperMode) return;

            IntPtr hwnd = WindowHelper.WindowFromPoint(p);
            if (hwnd != IntPtr.Zero)
            {
                IntPtr rootHwnd = GetAncestor(hwnd, GA_ROOT);
                if (rootHwnd == IntPtr.Zero) rootHwnd = hwnd;

                if (GetWindowRect(rootHwnd, out WindowHelper.RECT rect))
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        _highlighter?.HighlightWindow(rect);
                    });
                }
            }
        }

        private void MouseHook_LeftClickDetected(object? sender, MouseHook.Point p)
        {
            if (!_isSniperMode) return;

            IntPtr hwnd = WindowHelper.WindowFromPoint(p);
            if (hwnd != IntPtr.Zero)
            {
                IntPtr rootHwnd = GetAncestor(hwnd, GA_ROOT);
                if (rootHwnd == IntPtr.Zero) rootHwnd = hwnd;

                Process? targetProcess = WindowHelper.GetProcessFromWindow(rootHwnd);
                if (targetProcess != null)
                {
                    if (targetProcess.Id != Process.GetCurrentProcess().Id)
                    {
                        try
                        {
                            if (!targetProcess.HasExited)
                            {
                                targetProcess.Kill();
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                            {
                                System.Windows.MessageBox.Show($"Failed to kill process: {ex.Message}", "App-Killer Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            });
                        }
                    }
                }
            }

            DeactivateSniperMode();
        }

        private void MouseHook_RightClickDetected(object? sender, MouseHook.Point p)
        {
            if (_isSniperMode)
            {
                DeactivateSniperMode();
            }
        }

        private void KeyboardHook_EscapePressed(object? sender, EventArgs e)
        {
            if (_isSniperMode)
            {
                DeactivateSniperMode();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DeactivateSniperMode();
            MouseHook.Stop();
            KeyboardHook.Stop();
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
            base.OnExit(e);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetAncestor(IntPtr hwnd, uint flags);
        private const uint GA_ROOT = 2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out WindowHelper.RECT lpRect);
    }
}
