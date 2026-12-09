namespace GieldaPodrecznikow.Shared.Modele;

// Klasa z danymi studenta - używana zarówno dla sprzedających w ogłoszeniach, jak i dla zalogowanego konta
public sealed class DaneSprzedajacego
{
    // Podstawowe dane konta
    public required string Id { get; init; }
    public required string ImieNazwisko { get; init; }
    public string EmailUczelniany { get; init; } = string.Empty;
    public string NumerIndeksu { get; init; } = string.Empty;

    // Informacje wyświetlane w ramce "O sprzedającym"
    public required string DataDolaczeniaOpis { get; init; }
    public required string Lokalizacja { get; init; }
    public required double SredniaOcena { get; init; }
    public required int LiczbaOgloszen { get; init; }

    // Pierwsze litery imienia i nazwiska do kółka z awatarem (np. KK)
    public string Inicjaly => string.Concat(
        ImieNazwisko.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(czesc => char.ToUpperInvariant(czesc[0])));

    // Krótka wersja nazwy na górny pasek (np. "Michał S.")
    public string SkroconaNazwa
    {
        get
        {
            var czesci = ImieNazwisko.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return czesci.Length >= 2 ? $"{czesci[0]} {czesci[1][0]}." : ImieNazwisko;
        }
    }
}
