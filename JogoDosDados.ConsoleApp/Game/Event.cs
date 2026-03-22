namespace JogoDosDados.ConsoleApp.Game;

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
    Good,
    Bad,
    Luck
}