using System;

namespace ConsoleApp2
{
    internal class WindowController : WinApiBase
    {
        private const string TargetTitle = "TARGET_WINDOW_OLEXANDER";

        public bool TryGetWindow(out IntPtr hwnd)
        {
            hwnd = GetTargetWindow(TargetTitle);
            return hwnd != IntPtr.Zero;
        }

        public void ChangeTitle(IntPtr hwnd, string title) => SetWindowTitle(hwnd, title);
        public void Close(IntPtr hwnd) => CloseWindow(hwnd);
        public void Minimize(IntPtr hwnd) => MinimizeWindow(hwnd);
        public void Restore(IntPtr hwnd) => RestoreWindow(hwnd);
    }
}