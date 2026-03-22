namespace JogoDosDados.ConsoleApp;

using static JogoDosDados.ConsoleApp.Game.GameLogic;
using static Utils;

internal class Program
{
    private static void Main(string[] args)
    {
        while (true)
        {
            ConfigureGame();
            Run();
            if (!ContinuePrompt()) break;
            else ResetGame();
        }
    }
}