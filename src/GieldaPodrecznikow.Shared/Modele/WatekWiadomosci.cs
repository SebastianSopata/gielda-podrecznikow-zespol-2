namespace GieldaPodrecznikow.Shared.Modele;

// Pojedyncza wiadomość w czacie
public sealed class WiadomoscCzatu
{
    public required string Id { get; init; }
    public required string NadawcaImieNazwisko { get; init; }
    public required bool CzyWyslanaPrzezZalogowanego { get; init; }
    public required string Tresc { get; init; }
    public required DateTime DataWyslania { get; init; }
}

// Cała rozmowa ze sprzedającym przypisana do konkretnego ogłoszenia
public sealed class WatekWiadomosci
{
    // Której oferty i którego użytkownika dotyczy rozmowa
    public required string Id { get; init; }
    public required string OfertaId { get; init; }
    public required string TytulOferty { get; init; }
    public required decimal CenaOfertyPln { get; init; }
    public required string RozmowcaImieNazwisko { get; init; }
    public required string RozmowcaLokalizacja { get; init; }

    // Flaga nieprzeczytanej wiadomości (kropka / licznik w menu) i lista wiadomości
    public bool MaNieprzeczytane { get; set; }
    public List<WiadomoscCzatu> Wiadomosci { get; init; } = [];
}
