namespace JogoDosDados.ConsoleApp;

using JogoDosDados.ConsoleApp.Game;
using static Utils;
internal class Program
{
    private static void Main(string[] args)
    {
        GameLogic.ConfigureGame();
        GameLogic.Run();
    }
}