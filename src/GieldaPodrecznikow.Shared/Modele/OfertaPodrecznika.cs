namespace GieldaPodrecznikow.Shared.Modele;

// Model pojedynczego ogłoszenia z książką
public sealed class OfertaPodrecznika
{
    // Dane o samej książce i przedmiocie na studiach
    public required string Id { get; init; }
    public required string Tytul { get; init; }
    public required string Autor { get; init; }
    public required string KierunekStudiow { get; init; }
    public required string Przedmiot { get; init; }
    public required int Semestr { get; init; }

    // Przeliczenie semestru na rok studiów (potrzebne do filtra w wersji mobilnej)
    public int RokStudiow => (Semestr + 1) / 2;

    // Cena, stan i opis od sprzedającego
    public required StanPodrecznika Stan { get; init; }
    public required decimal CenaPln { get; init; }
    public required string Opis { get; init; }
    public required string Wydawnictwo { get; init; }
    public required int RokWydania { get; init; }

    // Kolory domyślnej okładki albo wgrane zdjęcie (jako base64)
    public required string KolorOkladkiGlowny { get; init; }
    public required string KolorOkladkiDodatkowy { get; init; }
    public string? WlasneZdjecieOkladkiDataUrl { get; init; }

    // Kto wystawił, kiedy i czy ktoś już kliknął "Kup teraz"
    public required DateTime DataDodania { get; init; }
    public required DaneSprzedajacego Sprzedajacy { get; init; }
    public bool CzyZarezerwowana { get; set; }

    // Gotowe teksty do wyświetlenia w szczegółach i na kafelku
    public string EtykietaPrzedmiotISemestr => $"{Przedmiot}, Semestr {Semestr}";

    public string EtykietaDatyDodania
    {
        get
        {
            var dni = (DateTime.Today - DataDodania.Date).Days;
            return dni switch
            {
                <= 0 => "Dzisiaj",
                1 => "Wczoraj",
                < 7 => $"{dni} dni temu",
                _ => DataDodania.ToString("dd.MM.yyyy")
            };
        }
    }
}
