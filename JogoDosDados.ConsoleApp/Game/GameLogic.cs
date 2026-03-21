using System.ComponentModel;
using System.Reflection;
using System.Security.Cryptography;

namespace JogoDosDados.ConsoleApp.Game;

public static class GameLogic
{
    public static int FinishLine;
    public static List<Player> Players = [];
    public static Event[] Events = [];

    public static void ConfigureGame(int finishLine)
    {
        FinishLine = finishLine;
        Events = new Event[Math.Max(3, 3 * finishLine / 10)];

        for (int i = 0; i < Events.Length; i++)
        {
            int pos;
            do
            {
                pos = RandomNumberGenerator.GetInt32(2, finishLine);
            }
            while (Events.Any(e => e != null && e.Position == pos));

            if (i < Events.Length / 3)
                Events[i] = new Event(pos, EventType.Bad);
            else if (i < 2 * Events.Length / 3)
                Events[i] = new Event(pos, EventType.Good);
            else
                Events[i] = new Event(pos, EventType.Luck);
        }
    }

    public static void Run()
    {
        while (true)
        {
            foreach (Player p in Players)
            {
                if (Turn(p))
                {
                    Console.WriteLine($"\n{p.Name} ganhou o jogo!");
                    ShowRanking();
                    return;
                }
            }

            Console.WriteLine("\n--- Fim de rodada ---");
            ShowRanking();
            Console.WriteLine();
        }
    }

    public static int RollDice() => RandomNumberGenerator.GetInt32(1, 7);

    public static bool Turn(Player player)
    {
        Console.WriteLine($"\n=== Vez de {player.Name} ===");
        Console.WriteLine($"Posição atual: {player.Position}");

        if (player.IsHuman)
        {
            Console.Write("Pressione enter para jogar o dado…");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Computador está jogando o dado…");
            Thread.Sleep(700);
        }

        int previousPos = player.Position;
        int diceRoll;

        do
        {
            diceRoll = RollDice();
            Console.WriteLine(diceRoll == 6
                ? $"O dado caiu no 6, {player.Name} pode jogar o dado novamente!"
                : $"O dado caiu no {diceRoll}");

            player.UpdatePos(diceRoll);
            Console.WriteLine($"{player.Name} avançou para a casa {player.Position}");

        } while (diceRoll == 6);

        Event? landedEvent = Events.FirstOrDefault(e => e.Position == player.Position);

        if (landedEvent != null)
        {
            switch (landedEvent.EventType)
            {
                case EventType.Good:
                    Console.WriteLine("Avanço extra: +3 casas.");
                    player.UpdatePos(3);
                    break;

                case EventType.Bad:
                    Console.WriteLine("Recuo: -2 casas.");
                    player.UpdatePos(-2);
                    break;

                case EventType.Luck:
                    if (!player.IsHuman)
                    {
                        Console.WriteLine("Ganho seguro: +1 casa.");
                        player.UpdatePos(1);
                        break;
                    }
                    Console.WriteLine("Casa da sorte! Você pode optar por um ganho seguro de +1 ou arriscar um efeito aleatório de -6 a +6.");
                    Console.Write("Deseja arriscar? (S para confirmar): ");
                    string choice = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

                    if (choice == "S")
                    {
                        int random = RandomNumberGenerator.GetInt32(-6, 7);

                        if (random > 0)
                            Console.WriteLine($"Sorte! Avance {random} {(random == 1 ? "casa" : "casas")}.");
                        else if (random < 0)
                            Console.WriteLine($"Azar… Volte {Math.Abs(random)} {(random == -1 ? "casa" : "casas")}.");
                        else
                            Console.WriteLine("Não aconteceu nada…");

                        player.UpdatePos(random);
                    }
                    else
                    {
                        Console.WriteLine("Ganho seguro: +1 casa.");
                        player.UpdatePos(1);
                    }
                    break;
            }
        }

        if (Players.Any(p => p != player && p.Position > player.Position))
            player.ResetMultiplier();
        else
            player.IncreaseMultiplier();

        if (player.Position >= FinishLine)
            return true;

        int progress = player.Position - previousPos;
        if (progress > 0)
            player.UpdateScore(progress * 100);

        Console.WriteLine($"{player.Name} agora está na posição {player.Position}");
        Console.WriteLine($"Pontuação de {player.Name}: {player.Score} | Multiplicador: ×{player.ScoreMultiplier:F2}");

        return false;
    }

    public static void ShowRanking()
    {
        Console.WriteLine("\n=== Ranking ===");
        foreach (Player player in Players.OrderByDescending(p => p.Position).ThenByDescending(p => p.Score))
        {
            Console.WriteLine($"{player.Name} - Posição: {player.Position}, Pontuação: {player.Score}, Multiplicador: x{player.ScoreMultiplier:F2}");
        }
    }

    public static void ShowEvents()
    {
        Console.WriteLine("\n=== Posições de evento ===");
        foreach (Event e in Events.OrderBy(e => e.Position))
        {
            Console.WriteLine($"Casa {e.Position}: {e.EventType.ToDescriptionString()}");
        }
    }
}
public class Player
{
    public Player(string name, bool isHuman)
    {
        Name = name;
        IsHuman = isHuman;
        Position = 0;
        Score = 0;
        ScoreMultiplier = 1;
    }

    public string Name;
    public bool IsHuman;
    public int Position;
    public int Score;
    public float ScoreMultiplier;

    public void UpdatePos(int number)
    {
        if (Position + number < 0)
            Position = 0;
        else
            Position += number;
    }

    public void UpdateScore(int amount)
    {
        Score += Convert.ToInt32(MathF.Round(amount * ScoreMultiplier, MidpointRounding.AwayFromZero));
    }

    public void IncreaseMultiplier()
    {
        ScoreMultiplier += 0.05f;
    }

    public void ResetMultiplier()
    {
        ScoreMultiplier = 1;
    }
}
public class Event
{
    public Event(int pos, EventType eventType)
    {
        Position = pos;
        EventType = eventType;
    }

    public int Position;
    public EventType EventType;
}

public enum EventType
{
    [Description("Avanço Extra")]
    Good,
    [Description("Recuo")]
    Bad,
    [Description("Casa da Sorte")]
    Luck
}

public static class EnumExtensions
{
    public static string ToDescriptionString(this Enum value)
    {
        FieldInfo fieldInfo = value.GetType().GetField(value.ToString())!;
        DescriptionAttribute[] attributes = 
            (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

        if (attributes != null && attributes.Length > 0)
        {
            return attributes[0].Description;
        }
        else
        {
            // Fallback to the default ToString() if no attribute is found
            return value.ToString(); 
        }
    }
}