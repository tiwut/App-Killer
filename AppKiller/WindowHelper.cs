using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace AppKiller
{
    public static class WindowHelper
    {
        private const uint WM_NCHITTEST = 0x0084;
        private const int HTCAPTION = 2;
        private const int HTSYSMENU = 3;
        private const int HTMINBUTTON = 8;
        private const int HTMAXBUTTON = 9;
        private const int HTCLOSE = 20;
        private const int HTTOP = 12;

        public static bool IsTitleBar(IntPtr hwnd, int x, int y)
        {
            IntPtr result = SendMessage(hwnd, WM_NCHITTEST, IntPtr.Zero, MakeLParam(x, y));
            int ht = result.ToInt32();

            if (ht == HTCAPTION || ht == HTSYSMENU || ht == HTMINBUTTON || ht == HTMAXBUTTON || ht == HTCLOSE || ht == HTTOP)
            {
                return true;
            }

            if (GetWindowRect(hwnd, out RECT rect))
            {
                if (y >= rect.Top && y <= rect.Top + 35 && x >= rect.Left && x <= rect.Right)
                {
                    return true;
                }
            }

            return false;
        }

        public static Process? GetProcessFromWindow(IntPtr hwnd)
        {
            GetWindowThreadProcessId(hwnd, out uint processId);
            if (processId > 0)
            {
                try
                {
                    return Process.GetProcessById((int)processId);
                }
                catch (ArgumentException)
                {
                    return null;
                }
            }
            return null;
        }

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(MouseHook.Point p);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private static IntPtr MakeLParam(int x, int y)
        {
            return (IntPtr)((y << 16) | (x & 0xFFFF));
        }
    }
}
