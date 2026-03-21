namespace JogoDosDados.ConsoleApp.Game;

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
