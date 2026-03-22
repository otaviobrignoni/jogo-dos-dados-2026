using System.Runtime.InteropServices;

namespace JogoDosDados.ConsoleApp;

public static class Utils
{
    public static void WriteTitle(string title, bool clear = true)
    {
        int width = title.Length + 2;

        if (clear) Console.Clear();
        else Console.WriteLine();
        Console.WriteLine("╔" + new string('═', width) + "╗");
        Console.WriteLine("║ " + title + " ║");
        Console.WriteLine("╚" + new string('═', width) + "╝");
        Console.WriteLine();
    }
    public static string Center(string text, int width)
    {
        if (text.Length >= width)
            return string.Concat(text.AsSpan(0, width - 1), "…");

        return text.PadLeft((width + text.Length) / 2).PadRight(width);
    }
    public static void ShowPrompt(string? msg = null)
    {
        Console.WriteLine(msg ?? "\nPressione ENTER para continuar…");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter) ;
    }
    public static bool ContinuePrompt()
    {
        Console.Clear();
        Console.Write("\nPressione ENTER para jogar novamente ou ESC para sair…");
        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.Enter: return true;
                case ConsoleKey.Escape: return false;
                default: break;
            }
        }
    }
    public static int GetInteger(string text)
    {
        while (true)
        {
            Console.Write(text);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Valor inválido. Tente novamente…");
        }
    }
    public static string GetString(string text)
    {
        Console.Write(text);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }
}
