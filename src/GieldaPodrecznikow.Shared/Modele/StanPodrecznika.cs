namespace GieldaPodrecznikow.Shared.Modele;

// Możliwe stany książki do wyboru przy wystawianiu i w filtrach
public enum StanPodrecznika
{
    Nowy,
    Dobry,
    Uzywany
}

public static class StanPodrecznikaRozszerzenia
{
    // Zamiana enuma na ładny napis z polskimi znakami do wyświetlania na stronie
    public static string NaPolskaEtykiete(this StanPodrecznika stan) => stan switch
    {
        StanPodrecznika.Nowy => "Nowy",
        StanPodrecznika.Dobry => "Dobry",
        StanPodrecznika.Uzywany => "Używany",
        _ => stan.ToString()
    };
}
