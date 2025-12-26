using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

class Program
{
    // ЗАВДАННЯ 1
    /*
    [DllImport("user32.dll")]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, int type);

    static void Main()
    {
        MessageBox(IntPtr.Zero, "Ім'я: Ілля", "Про мене", 0);
        MessageBox(IntPtr.Zero, "Вік: 16 років", "Про мене", 0);
        MessageBox(IntPtr.Zero, "Курс: Системне програмування", "Про мене", 0);
    }
    */

    // ЗАВДАННЯ 2
    /*
    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, string lParam);

    const int WM_SETTEXT = 0x000C;
    const int WM_CLOSE = 0x0010;

    static void Main()
    {
        IntPtr hWnd = FindWindow(null, "Моє вікно");

        if (hWnd != IntPtr.Zero)
        {
            // Змінити заголовок
            SendMessage(hWnd, WM_SETTEXT, IntPtr.Zero, "Новий заголовок");

            // Закрити вікно
            // SendMessage(hWnd, WM_CLOSE, IntPtr.Zero, null);
        }
        else
        {
            MessageBox(IntPtr.Zero, "Вікно не знайдено", "Помилка", 0);
        }
    }
    */

    // ЗАВДАННЯ 3
    /*
    [DllImport("kernel32.dll")]
    static extern bool Beep(int frequency, int duration);

    [DllImport("user32.dll")]
    static extern bool MessageBeep(uint type);

    static void Main()
    {
        Beep(400, 300);
        Thread.Sleep(500);

        Beep(600, 300);
        Thread.Sleep(500);

        Beep(800, 300);
        MessageBeep(0);
    }
    */

    // ЗАВДАННЯ 4
    /*
    [DllImport("user32.dll")]
    static extern bool SetWindowText(IntPtr hWnd, string lpString);

    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    static void Main()
    {
        IntPtr hWnd = FindWindow(null, "Форма");

        if (hWnd != IntPtr.Zero)
        {
            SetWindowText(hWnd, "Змінений заголовок");
        }
    }
    */
}
