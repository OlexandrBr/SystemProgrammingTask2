using System;
using System.Runtime.InteropServices;

namespace ConsoleApp2
{
    internal class WinApiBase
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        protected static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        protected static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, string? lParam);

        [DllImport("user32.dll")]
        protected static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        protected const uint WM_SETTEXT = 0x000C;
        protected const uint WM_CLOSE = 0x0010;
        protected const uint WM_SYSCOMMAND = 0x0112;

        protected static readonly IntPtr SC_MINIMIZE = new IntPtr(0xF020);
        protected static readonly IntPtr SC_RESTORE = new IntPtr(0xF120);

        protected IntPtr GetTargetWindow(string title)
        {
            return FindWindow(null, title);
        }

        protected void SetWindowTitle(IntPtr hwnd, string newTitle)
        {
            SendMessage(hwnd, WM_SETTEXT, IntPtr.Zero, newTitle);
        }

        protected void CloseWindow(IntPtr hwnd)
        {
            SendMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }

        protected void MinimizeWindow(IntPtr hwnd)
        {
            SendMessage(hwnd, WM_SYSCOMMAND, SC_MINIMIZE, IntPtr.Zero);
        }

        protected void RestoreWindow(IntPtr hwnd)
        {
            SendMessage(hwnd, WM_SYSCOMMAND, SC_RESTORE, IntPtr.Zero);
        }
    }
}