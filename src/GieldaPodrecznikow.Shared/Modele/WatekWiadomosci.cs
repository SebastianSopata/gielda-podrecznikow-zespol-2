namespace GieldaPodrecznikow.Shared.Modele;

// Pojedyncza wiadomość w czacie — pamięta ID nadawcy, dzięki czemu po przelogowaniu dymki ustawiają się po właściwej stronie
public sealed class WiadomoscCzatu
{
    public required string Id { get; init; }
    public required string NadawcaId { get; init; }
    public required string NadawcaImieNazwisko { get; init; }
    public required string Tresc { get; init; }
    public required DateTime DataWyslania { get; init; }

    public bool CzyWyslanaPrzez(string? uzytkownikId) =>
        !string.IsNullOrWhiteSpace(uzytkownikId)
        && string.Equals(NadawcaId, uzytkownikId, StringComparison.Ordinal);
}

// Rozmowa między kupującym a sprzedającym przypisana do konkretnego ogłoszenia
public sealed class WatekWiadomosci
{
    public required string Id { get; init; }
    public required string OfertaId { get; init; }
    public required string TytulOferty { get; init; }
    public required decimal CenaOfertyPln { get; init; }

    // Uczestnicy rozmowy (kupujący i sprzedający)
    public required string KupujacyId { get; init; }
    public required string KupujacyImieNazwisko { get; init; }
    public required string KupujacyLokalizacja { get; init; }

    public required string SprzedajacyId { get; init; }
    public required string SprzedajacyImieNazwisko { get; init; }
    public required string SprzedajacyLokalizacja { get; init; }

    // Lista ID użytkowników, którzy mają w tym wątku nieprzeczytaną wiadomość + historia wiadomości
    public HashSet<string> NieprzeczytaneDlaUzytkownikow { get; init; } = [];
    public List<WiadomoscCzatu> Wiadomosci { get; init; } = [];

    public bool CzyUczestniczy(string? uzytkownikId) =>
        !string.IsNullOrWhiteSpace(uzytkownikId)
        && (KupujacyId == uzytkownikId || SprzedajacyId == uzytkownikId);

    public string PobierzIdRozmowcy(string? aktualnyUzytkownikId) =>
        aktualnyUzytkownikId == SprzedajacyId ? KupujacyId : SprzedajacyId;

    public string PobierzNazweRozmowcy(string? aktualnyUzytkownikId) =>
        aktualnyUzytkownikId == SprzedajacyId ? KupujacyImieNazwisko : SprzedajacyImieNazwisko;

    public string PobierzLokalizacjeRozmowcy(string? aktualnyUzytkownikId) =>
        aktualnyUzytkownikId == SprzedajacyId ? KupujacyLokalizacja : SprzedajacyLokalizacja;

    public bool CzyMaNieprzeczytaneDla(string? aktualnyUzytkownikId) =>
        !string.IsNullOrWhiteSpace(aktualnyUzytkownikId)
        && NieprzeczytaneDlaUzytkownikow.Contains(aktualnyUzytkownikId);
}
