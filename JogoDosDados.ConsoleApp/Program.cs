using JogoDosDados.ConsoleApp.Game;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Jogo de Corrida dos Dados ===");

        int finishLine;
        do
        {
            Console.Write("Escolha um valor para a linha de chegada (mínimo 10): ");
        } while (!int.TryParse(Console.ReadLine(), out finishLine) || finishLine < 10);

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
}