using System.Runtime.InteropServices;

namespace virus
{
        class Program
        {
            static void Main()
            {
                Console.Title = "virus";

                Console.Write("window title: ");
                string title = Console.ReadLine();

                IntPtr hwnd = FindWindowByCaption(IntPtr.Zero, title);

                if (hwnd == IntPtr.Zero)
                {
                    Console.WriteLine("wrong");
                    return;
                }

                Console.WriteLine("1 - move");
                Console.WriteLine("2 - hide");
                Console.WriteLine("3 - show");
                Console.WriteLine("4 - minimize");
                Console.WriteLine("5 - rename");
                Console.WriteLine("6 - kill");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        MoveWindow(hwnd, 100, 100, 800, 600, true);
                        break;

                    case 2:
                        ShowWindow(hwnd, SW_HIDE);
                        break;

                    case 3:
                        ShowWindow(hwnd, SW_SHOW);
                        break;

                    case 4:
                        ShowWindow(hwnd, SW_MINIMIZE);
                        break;

                    case 5:
                        Console.Write("name: ");
                        string newName = Console.ReadLine();
                        SetWindowText(hwnd, newName);
                        break;

                    case 6:
                        SendMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                        break;
                }
            }

            // іменований параметр CharSet дозволяє задавати набір символів, що використовується файлом DLL.
            // при написанні С++ додатків зазвичай не задається явно використання MessageBoxA або MessageBoxW
            // — завдяки pragma, компілятор вже знає, який набір символів застосовується — ANSI або Unicode.
            // на С# ви можете задати цільовий набір символів для атрибуту Dlllmport, який буде вказувати, яку версію MessageBox викликати.
            [DllImport("user32.dll", CharSet = CharSet.Ansi)]
            static extern int MessageBox(IntPtr hWnd, string message, string caption, int options);

            // якщо необхідно назвати свій внутрішній метод на С# не так, як називається функція DLL,
            // то це дозволяє інший іменований параметр атрибуту Dlllmport - EntryPoint
            [DllImport("user32.dll", EntryPoint = "MessageBoxA")]
            static extern int MsgBx(IntPtr hWnd, string message, string caption, int options);

            // ====================================================================================

            [DllImport("user32.dll", EntryPoint = "SetCursorPos", SetLastError = true)]
            static extern bool SetCursorPosition(int X, int Y);

            [DllImport("user32.dll")]
            static extern int GetSystemMetrics(int nIndex);

            const int SM_CXSCREEN = 0; // ширина екрану
            const int SM_CYSCREEN = 1; // висота экрану

            [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
            public static extern bool SetWindowText(IntPtr hwnd, string lpString);

            [DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
            static extern IntPtr FindWindowByCaption(IntPtr ZeroOnly, string lpWindowName);

            [DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true, CharSet = CharSet.Auto)]
            static extern IntPtr FindWindowByClass(string lpClassName, IntPtr lpWindowName);

            [DllImport("msvcrt.dll", EntryPoint = "rand")]
            public static extern int Rand();

            // ====================================================================================

            [DllImport("kernel32.dll", SetLastError = true)]
            static extern bool SetConsoleCursorPosition(IntPtr hConsoleOutput, COORD dwCursorPosition);

            [DllImport("kernel32.dll", SetLastError = true)]
            static extern IntPtr GetStdHandle(int nStdHandle);

            const int STD_OUTPUT_HANDLE = -11;

            [StructLayout(LayoutKind.Sequential)]
            public struct COORD
            {
                public short X;
                public short Y;
                public COORD(short x, short y)
                {
                    X = x;
                    Y = y;
                }
            }

            // ================= Додані WinAPI для менеджера вікон =================

            [DllImport("user32.dll")]
            static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

            [DllImport("user32.dll")]
            static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

            [DllImport("user32.dll")]
            static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

            [DllImport("user32.dll")]
            static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

            const int SW_HIDE = 0;
            const int SW_SHOW = 5;
            const int SW_MINIMIZE = 6;

            const int WM_CLOSE = 0x0010;
        }
    }
}
