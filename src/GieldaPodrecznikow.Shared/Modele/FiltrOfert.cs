namespace GieldaPodrecznikow.Shared.Modele;

// Opcje sortowania wyników na liście
public enum OpcjaSortowaniaOfert
{
    Najnowsze,
    CenaRosnaco,
    CenaMalejaco,
    NajwyzszaOcenaSprzedajacego
}

// Trzyma aktualnie wybrane filtry i tekst z wyszukiwarki
public sealed class FiltrOfert
{
    public const string OpcjaWszystkieKierunki = "Wszystkie";

    // Domyślne ustawienia filtrów na starcie
    public string FrazaWyszukiwania { get; set; } = string.Empty;
    public string KierunekStudiow { get; set; } = OpcjaWszystkieKierunki;
    public int? RokStudiow { get; set; }
    public decimal CenaMinimalna { get; set; } = 0;
    public decimal CenaMaksymalna { get; set; } = 200;
    public StanPodrecznika? WybranyStan { get; set; }
    public OpcjaSortowaniaOfert Sortowanie { get; set; } = OpcjaSortowaniaOfert.Najnowsze;

    // Sprawdza czy cokolwiek jest przefiltrowane (żeby wiedzieć czy pokazać przycisk "Wyczyść filtry")
    public bool CzySaAktywneFiltry =>
        !string.IsNullOrWhiteSpace(FrazaWyszukiwania)
        || !string.Equals(KierunekStudiow, OpcjaWszystkieKierunki, StringComparison.OrdinalIgnoreCase)
        || RokStudiow.HasValue
        || CenaMinimalna > 0
        || CenaMaksymalna < 200
        || WybranyStan.HasValue
        || Sortowanie != OpcjaSortowaniaOfert.Najnowsze;

    // Reset wszystkich filtrów do stanu początkowego
    public void WyczyscFiltry()
    {
        FrazaWyszukiwania = string.Empty;
        KierunekStudiow = OpcjaWszystkieKierunki;
        RokStudiow = null;
        CenaMinimalna = 0;
        CenaMaksymalna = 200;
        WybranyStan = null;
        Sortowanie = OpcjaSortowaniaOfert.Najnowsze;
    }
}
