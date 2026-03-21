using System.ComponentModel;
using System.Reflection;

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