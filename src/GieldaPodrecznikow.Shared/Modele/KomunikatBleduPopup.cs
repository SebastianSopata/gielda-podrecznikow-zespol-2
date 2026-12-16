namespace GieldaPodrecznikow.Shared.Modele;

// Model okienka pop-up z komunikatem o błędzie (np. brak połączenia, niepełny formularz, błąd logowania)
public sealed class KomunikatBleduPopup
{
    public required string Tytul { get; init; }
    public required string Opis { get; init; }
    public string KodBledu { get; init; } = "ERR_APP";
    public IReadOnlyList<string> ListaSzczegolow { get; init; } = [];
    public bool CzyBladPolaczenia { get; init; }
    public string? TekstPrzyciskuAkcji { get; init; }
    public string? AdresPrzyciskuAkcji { get; init; }
}
