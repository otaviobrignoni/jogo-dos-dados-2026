using JogoDosDados.ConsoleApp.Game;

internal class Program
{
    private static void Main(string[] args)
    {
        int finishLine = ShowTrackSelectionMenu();
        int humanPlayers;
        do
        {
            Console.Write("Quantidade de jogadores humanos: ");
        } while (!int.TryParse(Console.ReadLine(), out humanPlayers) || humanPlayers < 0);

        int cpuPlayers;
        do
        {
            Console.Write("Quantidade de CPUs: ");
        } while (!int.TryParse(Console.ReadLine(), out cpuPlayers) || cpuPlayers < 0);

        for (int i = 0; i < humanPlayers; i++)
        {
            Console.Write($"Digite o nome do jogador {i + 1}: ");
            string name = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(name))
                name = $"Jogador {i + 1}";

            GameLogic.Players.Add(new Player(name, true));
        }

        for (int i = 0; i < cpuPlayers; i++)
        {
            GameLogic.Players.Add(new Player($"CPU {i + 1}", false));
        }

        if (GameLogic.Players.Count == 0)
        {
            Console.WriteLine("Nenhum jogador foi adicionado, saindo…");
            return;
        }

        GameLogic.ConfigureGame(finishLine);
        GameLogic.ShowEvents();
        GameLogic.Run();
    }
    static int ShowTrackSelectionMenu()
    {
        string[] options =
        {
        "Curta (10)",
        "Padrão (30)",
        "Longa (60)",
        "Maratona (100)"
    };

        int[] values = { 10, 30, 60, 100 };

        int selected = 0;

        ConsoleKey key;

        do
        {
            Console.Clear();

            Console.WriteLine("=== Jogo de Corrida dos Dados ===\n");
            Console.WriteLine("Escolha o tamanho da corrida:\n");

            for (int i = 0; i < options.Length; i++)
            {
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"> {options[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {options[i]}");
                }
            }

            key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selected = (selected - 1 + options.Length) % options.Length;
                    break;

                case ConsoleKey.DownArrow:
                    selected = (selected + 1) % options.Length;
                    break;
            }

        } while (key != ConsoleKey.Enter);

        return values[selected];
    }
}