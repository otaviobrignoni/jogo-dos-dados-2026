namespace JogoDosDados.ConsoleApp.Game;

using static JogoDosDados.ConsoleApp.Utils;
using System.Security.Cryptography;

public static class GameLogic
{
    public static int FinishLine;
    public static List<Player> Players = [];
    public static Event[] Events = [];
    public static void ResetGame()
    {
        Players = [];
        Events = [];
    }
    public static void ConfigureGame()
    {
        FinishLine = ShowTrackSelectionMenu();
        Console.CursorVisible = true;

        WriteTitle("Configuração do Jogo");
        int realPlayers = GetInteger("Quantidade de jogadores: ");
        int cpuPlayers = GetInteger("Quantideade de CPUs: ");
        Console.WriteLine();
        for (int i = 0; i < realPlayers; i++)
        {
            string name = GetString($"Digite o nome do jogador {i + 1}: ");

            if (string.IsNullOrWhiteSpace(name))
                name = $"Jogador {i + 1}";

            Players.Add(new Player(name, false));
        }

        for (int i = 0; i < cpuPlayers; i++)
            Players.Add(new Player($"CPU {i + 1}", true));

        Events = new Event[3 * FinishLine / 10];

        for (int i = 0; i < Events.Length; i++)
        {
            int pos;

            do pos = RandomNumberGenerator.GetInt32(2, FinishLine);
            while (Events.Any(e => e != null && e.Position == pos));

            if (i < Events.Length / 3)
                Events[i] = new Event(pos, EventType.Bad);
            else if (i < 2 * Events.Length / 3)
                Events[i] = new Event(pos, EventType.Good);
            else
                Events[i] = new Event(pos, EventType.Luck);
        }
        ShowEvents();
    }
    public static void Run()
    {
        while (true)
        {
            foreach (Player p in Players)
            {
                if (Turn(p))
                {
                    WriteTitle($"{p.Name} ganhou o jogo!");
                    ShowRanking();
                    return;
                }
            }
            WriteTitle("Fim de rodada");
            ShowRanking();
        }
    }
    static bool Turn(Player player)
    {
        int previousPos = player.Position;
        StartTurn(player);
        RollDice(player);
        RunEvent(player, GetEventAtPlayerPos(player));
        CalculateMultiplier(player);
        CalculateScore(player, previousPos);
        if (HasPlayerWon(player)) return true;
        ShowSummary(player);
        return false;
    }
    static void StartTurn(Player player)
    {
        WriteTitle($"Vez de {player.Name}");
        Console.WriteLine($"Posição atual: {player.Position}");

        if (player.IsCPU)
        {
            Console.WriteLine("Computador está jogando o dado…");
            Thread.Sleep(500);
        }
        else
        {
            ShowPrompt("Pressione ENTER para jogar o dado…");
        }
    }
    static void RollDice(Player player)
    {
        int diceRoll;
        do
        {
            diceRoll = RandomNumberGenerator.GetInt32(1, 7);
            Console.WriteLine(diceRoll == 6 ? $"\nO dado caiu no 6, {player.Name} pode jogar o dado novamente!" : $"\nO dado caiu no {diceRoll}");
            player.UpdatePos(diceRoll);
        } while (diceRoll == 6);

        Console.WriteLine($"{player.Name} avançou para a casa {player.Position}.");
    }
    static Event? GetEventAtPlayerPos(Player player) => Events.FirstOrDefault(e => e.Position == player.Position);
    static void RunEvent(Player player, Event? landedEvent)
    {
        if (landedEvent is null) return;

        WriteTitle("EVENTO", false);

        switch (landedEvent.EventType)
        {
            case EventType.Good:
                RunGoodEvent(player);
                break;
            case EventType.Bad:
                RunBadEvent(player);
                break;
            case EventType.Luck:
                RunLuckEvent(player);
                break;
        }
    }
    static void RunGoodEvent(Player player)
    {
        Console.WriteLine("Avanço extra: +3 casas.");
        player.UpdatePos(3);
    }
    static void RunBadEvent(Player player)
    {
        Console.WriteLine("Recuo: -2 casas.");
        player.UpdatePos(-2);
    }
    static void RunLuckEvent(Player player)
    {
        Console.WriteLine("Casa da sorte! Você pode optar por um ganho seguro de +1 ou arriscar um efeito aleatório de -6 a +6.\n");

        if (ShouldRiskLuckEvent(player))
        {
            RiskyLuckOutcome(player);
        }
        else
        {
            SafeLuckOutcome(player);
        }
    }
    static bool ShouldRiskLuckEvent(Player player)
    {
        bool risk;
        if (player.IsCPU)
        {
            if (player.Position < Players.Max(p => p.Position))
                risk = RandomNumberGenerator.GetInt32(1, 11) > 8;
            else
                risk = RandomNumberGenerator.GetInt32(1, 11) <= 8;

            Console.WriteLine(risk ? "CPU decidiu arriscar…" : "CPU decidiu jogar seguro…");
        }
        else
        {
            Console.Write("Deseja arriscar? (S para confirmar): ");
            risk = (Console.ReadLine()?.Trim().ToUpperInvariant() ?? "") == "S";
        }
        return risk;
    }
    static void SafeLuckOutcome(Player player)
    {
        Console.WriteLine("Ganho seguro: +1 casa.");
        player.UpdatePos(1);
    }
    static void RiskyLuckOutcome(Player player)
    {
        int random = RandomNumberGenerator.GetInt32(-6, 7);

        if (random > 0)
            Console.WriteLine($"\nSorte! Avance {random} {(random == 1 ? "casa" : "casas")}.");
        else if (random < 0)
            Console.WriteLine($"\nAzar… Volte {Math.Abs(random)} {(random == -1 ? "casa" : "casas")}.");
        else
            Console.WriteLine("\nNão aconteceu nada…");

        player.UpdatePos(random);
    }
    static void CalculateMultiplier(Player player)
    {
        if (player.Position == Players.Max(p => p.Position))
            player.IncreaseMultiplier();
    }
    static void CalculateScore(Player player, int previousPos)
    {
        int placesAdvanced = player.Position - previousPos;
        if (placesAdvanced > 0)
            player.UpdateScore(placesAdvanced * 100);
    }
    static bool HasPlayerWon(Player player) => player.Position >= FinishLine;
    static void ShowSummary(Player player)
    {
        Console.WriteLine($"\n{player.Name} agora está na posição {player.Position}");
        Console.WriteLine($"Pontuação de {player.Name}: {player.Score} | Multiplicador: ×{player.ScoreMultiplier:F2}");
        ShowPrompt();
    }
    static int ShowTrackSelectionMenu()
    {
        Console.CursorVisible = false;
        string[] options = ["Curta (10)", "Padrão (30)", "Longa (60)", "Maratona (100)"];
        int[] values = [10, 30, 60, 100];
        int selected = 1;

        while (true)
        {
            WriteTitle("JOGO DE CORRIDA DOS DADOS");

            for (int i = 0; i < options.Length; i++)
            {
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"> {options[i]}");
                    Console.ResetColor();
                }
                else
                    Console.WriteLine($"  {options[i]}");
            }
            Console.WriteLine("\n↕ selecionar | ↵ confirmar");

            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selected = (selected - 1 + options.Length) % options.Length;
                    break;
                case ConsoleKey.DownArrow:
                    selected = (selected + 1) % options.Length;
                    break;
                case ConsoleKey.Enter:
                    return values[selected];
            }
        }
    }
    static void ShowRanking()
    {
        var ranking = Players.OrderByDescending(p => p.Position).ThenByDescending(p => p.Score).ToList();

        const int colRank = 4;
        const int colName = 16;
        const int colPos = 9;
        const int colScore = 11;
        const int colMult = 15;

        string top = $"┌{new string('─', colRank)}┬{new string('─', colName)}┬{new string('─', colPos)}┬{new string('─', colScore)}┬{new string('─', colMult)}┐";
        string titles = $"│{Center("##", colRank)}" + $"│{Center("Nome", colName)}" + $"│{Center("Posição", colPos)}" + $"│{Center("Pontuação", colScore)}" + $"│{Center("Multiplicador", colMult)}│";
        string middle = $"├{new string('─', colRank)}┼{new string('─', colName)}┼{new string('─', colPos)}┼{new string('─', colScore)}┼{new string('─', colMult)}┤";
        string bottom = $"└{new string('─', colRank)}┴{new string('─', colName)}┴{new string('─', colPos)}┴{new string('─', colScore)}┴{new string('─', colMult)}┘";


        Console.WriteLine("•Ranking•");
        Console.WriteLine(top);
        Console.WriteLine(titles);
        Console.WriteLine(middle);
        for (int i = 0; i < ranking.Count; i++)
        {
            Player player = ranking[i];

            string name = player.Name.Length > colName - 2 ? string.Concat(player.Name.AsSpan(0, colName - 3), "…") : player.Name;

            Console.WriteLine($"│ {(i + 1).ToString().PadLeft(colRank - 2)} " + $"│ {name.PadRight(colName - 2)} " + $"│ {player.Position.ToString().PadLeft(colPos - 2)} " + $"│ {player.Score.ToString().PadLeft(colScore - 2)} " + $"│ {$"x{player.ScoreMultiplier:F2}".PadLeft(colMult - 2)} │");
        }
        Console.WriteLine(bottom);
        ShowPrompt();
    }
    static void ShowEvents()
    {
        Console.Clear();
        Console.CursorVisible = false;
        var groupedEvents = Events.GroupBy(e => e.EventType).ToDictionary(g => g.Key, g => g.Select(e => e.Position).OrderBy(p => p).ToList());
        int width;
        if (Events.Length <= 9)
            width = 30;
        else if (Events.Length == 18)
            width = 40;
        else
            width = 56;

        Console.WriteLine();
        Console.WriteLine($"┌{new string('─', width)}┐");
        Console.WriteLine($"│{Center("Posições de Evento Sorteadas", width)}│");
        Console.WriteLine($"├{new string('─', width)}┤");
        PrintLine(" Avanço Extra", EventType.Good);
        PrintLine(" Recuo", EventType.Bad);
        PrintLine(" Casa da Sorte", EventType.Luck);
        Console.WriteLine($"└{new string('─', width)}┘");

        void PrintLine(string label, EventType type)
        {
            string content = $"{label}: {string.Join(", ", groupedEvents[type]) + "."}";
            Console.WriteLine($"│{content.PadRight(width)}│");
        }
        ShowPrompt();
    }
}