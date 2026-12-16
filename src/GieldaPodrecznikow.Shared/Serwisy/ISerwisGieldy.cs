using GieldaPodrecznikow.Shared.Modele;

namespace GieldaPodrecznikow.Shared.Serwisy;

// Interfejs głównego serwisu giełdy - spina logowanie, listę ogłoszeń i wiadomości
public interface ISerwisGieldy
{
    // Event odpalany przy zmianach (np. po zalogowaniu albo dodaniu książki), żeby odświeżyć widok
    event Action? StanZmieniony;
    event Action<string>? PowiadomienieDodane;
    event Action<KomunikatBleduPopup>? BladPopupZgloszony;

    // Obsługa błędów pop-up i symulacji awarii połączenia
    bool CzySymulacjaBrakuPolaczenia { get; set; }
    void ZglosBladPopup(KomunikatBleduPopup blad);
    void ZglosBladWalidacji(string opis, IEnumerable<string>? szczegoly = null, string tytul = "Uzupełnij wymagane dane");
    void ZglosBladPolaczenia(string? wykonywanaAkcja = null);
    bool SprawdzPolaczenieLubZglosBlad(string wykonywanaAkcja);

    // Logowanie i dane zalogowanego studenta
    bool CzyZalogowany { get; }
    DaneSprzedajacego? AktualnyUzytkownik { get; }
    IReadOnlyList<DaneSprzedajacego> PobierzKontaTestowe();
    (bool Sukces, string? KomunikatBledu) Zaloguj(string email, string haslo);
    (bool Sukces, string? KomunikatBledu) Zarejestruj(string imieNazwisko, string email, string haslo);
    void Wyloguj();
    bool CzyOfertaNalezyDoZalogowanego(OfertaPodrecznika oferta);

    // Obsługa ogłoszeń z podręcznikami
    IReadOnlyList<string> DostepneKierunkiStudiow { get; }
    IReadOnlyList<OfertaPodrecznika> PobierzOferty(FiltrOfert? filtr = null);
    IReadOnlyList<OfertaPodrecznika> PobierzMojeOferty();
    OfertaPodrecznika? PobierzOfertePoId(string id);
    OfertaPodrecznika DodajOferte(DaneNowejOferty nowaOferta);
    void UsunOferte(string id);
    bool ZarezerwujOferte(string id);

    // Obsługa czatu między studentami
    IReadOnlyList<WatekWiadomosci> PobierzWatkiWiadomosci();
    int PobierzLiczbeNieprzeczytanych();
    WatekWiadomosci WyslijWiadomoscDoOferty(string ofertaId, string trescWiadomosci);
    void WyslijWiadomoscWWatku(string watekId, string trescWiadomosci);
    void OznaczWatekJakoPrzeczytany(string watekId);
}
