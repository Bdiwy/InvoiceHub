using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Api;

internal static class ConsoleBannerInitializer
{
    [ModuleInitializer]
    internal static void Init()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "wwwroot", "portal-banner.txt");
        if (!File.Exists(path))
            path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "portal-banner.txt");

        if (!File.Exists(path))
            return;

        var prev = Console.ForegroundColor;
        var lines = File.ReadAllLines(path);
        for (int i = 0; i < lines.Length; i++)
        {
            Console.ForegroundColor = i is >= 3 and <= 8 ? ConsoleColor.Cyan : ConsoleColor.Green;
            Console.WriteLine(lines[i]);
        }
        Console.ForegroundColor = prev;
    }
}