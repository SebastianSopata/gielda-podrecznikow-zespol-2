namespace GieldaPodrecznikow.Shared.Models;

public enum BookCondition
{
    Nowy,
    Dobry,
    Uzywany
}

public static class BookConditionExtensions
{
    public static string ToPolishLabel(this BookCondition condition) => condition switch
    {
        BookCondition.Nowy => "Nowy",
        BookCondition.Dobry => "Dobry",
        BookCondition.Uzywany => "Używany",
        _ => condition.ToString()
        
    };
}