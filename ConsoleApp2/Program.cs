using System;
using System.Runtime.InteropServices;

internal class Program
{

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);


    const uint WM_SETTEXT = 0x000C;   
    const uint WM_CLOSE = 0x0010;
    const uint WM_SYSCOMMAND = 0x0112;
    const uint SC_MAXIMIZE = 0xF030;
    const uint SC_MINIMIZE = 0xF020;
    const uint SC_RESTORE = 0xF120;
    static void Main(string[] args)
    {
        string targetTitle = "TARGET_WINDOW_OLEXANDER";

        Console.WriteLine("Шукаю вікно: " + targetTitle);
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        IntPtr hWnd = FindWindow(null, targetTitle);

        if (hWnd == IntPtr.Zero)
        {
            Console.WriteLine("Вікно НЕ знайдено. Перевір:");
            Console.WriteLine("1) WinForms запущений і не закритий");
            Console.WriteLine("2) Заголовок точно: " + targetTitle);
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Вікно знайдено! handle = " + hWnd);

        Console.WriteLine("1 - Змінити заголовок");
        Console.WriteLine("2 - Закрити вікно");
        Console.WriteLine("3 - Згорнути/розгорнути (мій варіант)");
        Console.Write("Вибір: ");
        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Write("Введи новий заголовок: ");
            string? newTitle = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newTitle))
                newTitle = "Новий заголовок";

            SendMessage(hWnd, WM_SETTEXT, IntPtr.Zero, newTitle);
            Console.WriteLine("Заголовок змінено.");
        }
        else if (choice == "2")
        {
            SendMessage(hWnd, WM_CLOSE, IntPtr.Zero, "");
            Console.WriteLine("Команда на закриття відправлена.");
        }
        else if (choice == "3")
        {
            Console.WriteLine("1 - Згорнути");
            Console.WriteLine("2 - Розгорнути");
            Console.WriteLine("3 - Відновити");
            Console.Write("Вибір: ");
            string m = Console.ReadLine();

            if (m == "1")
                SendMessage(hWnd, WM_SYSCOMMAND, (IntPtr)SC_MINIMIZE, IntPtr.Zero);
            else if (m == "2")
                SendMessage(hWnd, WM_SYSCOMMAND, (IntPtr)SC_MAXIMIZE, IntPtr.Zero);
            else
                SendMessage(hWnd, WM_SYSCOMMAND, (IntPtr)SC_RESTORE, IntPtr.Zero);

            Console.WriteLine("Готово.");
        }
        else
        {
            Console.WriteLine("Невірний вибір.");
        }

        Console.WriteLine("Enter щоб вийти...");
        Console.ReadLine();
    }
}