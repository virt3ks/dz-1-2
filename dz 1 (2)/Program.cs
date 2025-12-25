using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "child")
        {
            RunAsChild();
            return;
        }

        RunAsParent();
    }

    static void RunAsParent()
    {
        Console.WriteLine("Батьківський процес запущено.");

        string exePath = Process.GetCurrentProcess().MainModule.FileName;

        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = "child",
            UseShellExecute = false
        };

        Process child = Process.Start(startInfo);

        Console.WriteLine("Очікування завершення дочірнього процесу...");
        child.WaitForExit();

        Console.WriteLine($"Дочірній процес завершився з кодом: {child.ExitCode}");
        Console.WriteLine("Натисніть Enter для виходу...");
        Console.ReadLine();
    }

    static void RunAsChild()
    {
        Console.WriteLine("Дочірній процес запущено.");
        Console.WriteLine("Натисніть Enter для завершення...");
        Console.ReadLine();

        Console.WriteLine("Дочірній процес завершується з кодом 7");
        Environment.Exit(7);
    }
}
