using System.ComponentModel.DataAnnotations;
using System.Globalization;
using GieldaPodrecznikow.Shared.Modele;

namespace GieldaPodrecznikow.Shared.Serwisy;

// Główny serwis trzymający dane w pamięci RAM (konta, wystawione podręczniki i czat)
public sealed class SerwisGieldy : ISerwisGieldy
{
    public const string DomyslneHasloTestowe = "student123";
    public const string LinkDokumentacjiTechnicznej =
        "https://www.overleaf.com/project/6b100edadf76dac934e45395/share#edf7e3ca160c620718c7e0100605c91e18c003656c7940f5";

    private readonly object _blokada = new();
    private readonly List<OfertaPodrecznika> _oferty;
    private readonly List<WatekWiadomosci> _watkiWiadomosci;
    private readonly List<(DaneSprzedajacego Profil, string Haslo)> _kontaStudentow;
    private readonly HashSet<string> _idsKontTestowych;
    private DaneSprzedajacego? _zalogowanyStudent;
    private bool _czySymulacjaBrakuPolaczenia;

    public event Action? StanZmieniony;
    public event Action<string>? PowiadomienieDodane;
    public event Action<KomunikatBleduPopup>? BladPopupZgloszony;

    public bool CzySymulacjaBrakuPolaczenia
    {
        get => _czySymulacjaBrakuPolaczenia;
        set
        {
            if (_czySymulacjaBrakuPolaczenia == value) return;
            _czySymulacjaBrakuPolaczenia = value;
            StanZmieniony?.Invoke();
        }
    }

    // --- Stan logowania i lista kierunków do wyboru ---
    public bool CzyZalogowany => _zalogowanyStudent is not null;

    public DaneSprzedajacego? AktualnyUzytkownik => _zalogowanyStudent;

    public IReadOnlyList<string> DostepneKierunkiStudiow { get; } =
    [
        "Informatyka",
        "Fizyka",
        "Matematyka",
        "Elektronika",
        "Automatyka i Robotyka",
        "Zarządzanie"
    ];

    // --- Przykładowe dane wrzucane na start aplikacji ---
    public SerwisGieldy()
    {
        // Nasze konta studenckie do szybkiego przetestowania logowania
        var kontoMichal = new DaneSprzedajacego
        {
            Id = "student-180070",
            ImieNazwisko = "Michał Skowroński",
            EmailUczelniany = "s180070@student.uken.krakow.pl",
            NumerIndeksu = "180070",
            DataDolaczeniaOpis = "październik 2023",
            Lokalizacja = "Kraków",
            SredniaOcena = 4.9,
            LiczbaOgloszen = 2
        };

        var kontoSebastian = new DaneSprzedajacego
        {
            Id = "student-177948",
            ImieNazwisko = "Sebastian Sopata",
            EmailUczelniany = "s177948@student.uken.krakow.pl",
            NumerIndeksu = "177948",
            DataDolaczeniaOpis = "październik 2023",
            Lokalizacja = "Kraków (Kampus UKEN)",
            SredniaOcena = 5.0,
            LiczbaOgloszen = 1
        };

        _kontaStudentow =
        [
            (kontoMichal, DomyslneHasloTestowe),
            (kontoSebastian, DomyslneHasloTestowe)
        ];
        _idsKontTestowych = _kontaStudentow.Select(k => k.Profil.Id).ToHashSet(StringComparer.Ordinal);

        // Inni studenci wystawiający książki na giełdzie
        var katarzyna = new DaneSprzedajacego
        {
            Id = "seller-1",
            ImieNazwisko = "Katarzyna Kowalska",
            EmailUczelniany = "katarzyna.kowalska@student.uken.krakow.pl",
            DataDolaczeniaOpis = "styczeń 2022",
            Lokalizacja = "Kraków (Podchorążych)",
            SredniaOcena = 4.8,
            LiczbaOgloszen = 14
        };

        var jakub = new DaneSprzedajacego
        {
            Id = "seller-2",
            ImieNazwisko = "Jakub Nowak",
            EmailUczelniany = "jakub.nowak@student.uken.krakow.pl",
            DataDolaczeniaOpis = "październik 2021",
            Lokalizacja = "Kraków (Bronowice)",
            SredniaOcena = 4.9,
            LiczbaOgloszen = 9
        };

        var anna = new DaneSprzedajacego
        {
            Id = "seller-3",
            ImieNazwisko = "Anna Zielińska",
            EmailUczelniany = "anna.zielinska@student.agh.edu.pl",
            DataDolaczeniaOpis = "marzec 2023",
            Lokalizacja = "Kraków",
            SredniaOcena = 4.7,
            LiczbaOgloszen = 6
        };

        var piotr = new DaneSprzedajacego
        {
            Id = "seller-4",
            ImieNazwisko = "Piotr Wiśniewski",
            EmailUczelniany = "piotr.wisniewski@student.put.poznan.pl",
            DataDolaczeniaOpis = "wrzesień 2022",
            Lokalizacja = "Poznań",
            SredniaOcena = 4.6,
            LiczbaOgloszen = 11
        };

        var dzisiaj = DateTime.Today;

        // Startowe ogłoszenia z podręcznikami
        _oferty =
        [
            new OfertaPodrecznika
            {
                Id = "oferta-1",
                Tytul = "Analiza Matematyczna",
                Autor = "Michał Gewert",
                KierunekStudiow = "Fizyka",
                Przedmiot = "Fizyka",
                Semestr = 3,
                Stan = StanPodrecznika.Dobry,
                CenaPln = 45,
                Opis = "Sprzedam Gewerta po analizie, kurs zaliczony więc puszczam dalej :) Książka w spoko stanie, mało używana, rogi lekko zagięte od plecaka. Odbiór na Podchorążych w Krakowie albo wysyłka.",
                Wydawnictwo = "GiS / Springer",
                RokWydania = 2021,
                KolorOkladkiGlowny = "#17484f",
                KolorOkladkiDodatkowy = "#2d7d84",
                DataDodania = dzisiaj,
                Sprzedajacy = katarzyna
            },
            new OfertaPodrecznika
            {
                Id = "oferta-2",
                Tytul = "Wprowadzenie do algorytmów",
                Autor = "Thomas H. Cormen",
                KierunekStudiow = "Informatyka",
                Przedmiot = "Algorytmy i struktury danych",
                Semestr = 3,
                Stan = StanPodrecznika.Dobry,
                CenaPln = 120,
                Opis = "Gruby Cormen w twardej oprawie, kupiony na ASD. W środku zero zakreślaczy, leżał głównie na biurku przed kolosem. Mogę podrzucić pod główny budynek UKEN między zajęciami.",
                Wydawnictwo = "Wydawnictwo Naukowe PWN",
                RokWydania = 2020,
                KolorOkladkiGlowny = "#1e3a5f",
                KolorOkladkiDodatkowy = "#3b82f6",
                DataDodania = dzisiaj.AddDays(-1),
                Sprzedajacy = jakub
            },
            new OfertaPodrecznika
            {
                Id = "oferta-3",
                Tytul = "Algebra liniowa 1. Definicje, twierdzenia, wzory",
                Autor = "Teresa Jurlewicz, Zbigniew Skoczylas",
                KierunekStudiow = "Matematyka",
                Przedmiot = "Algebra liniowa",
                Semestr = 1,
                Stan = StanPodrecznika.Dobry,
                CenaPln = 35,
                Opis = "Klasyk na 1 semestr na UKEN, bez tego ciężko ogarnąć macierze i liczby zespolone. Gdzieś na dwóch stronach delikatnie zaznaczone zadania ołówkiem, mogę wymazać.",
                Wydawnictwo = "Oficyna Wydawnicza GiS",
                RokWydania = 2022,
                KolorOkladkiGlowny = "#214e4b",
                KolorOkladkiDodatkowy = "#34a0a4",
                DataDodania = dzisiaj.AddDays(-1),
                Sprzedajacy = katarzyna
            },
            new OfertaPodrecznika
            {
                Id = "oferta-4",
                Tytul = "Czysty kod. Podręcznik dobrego programisty",
                Autor = "Robert C. Martin",
                KierunekStudiow = "Informatyka",
                Przedmiot = "Inżynieria oprogramowania",
                Semestr = 4,
                Stan = StanPodrecznika.Nowy,
                CenaPln = 68,
                Opis = "Kupiłam na projekt z IO, ale ostatecznie czytałam PDF-a na tablecie, więc książka właściwie nowa, nawet nie rozgięta na grzbiecie. Wysyłka inpostem jeszcze dziś.",
                Wydawnictwo = "Helion",
                RokWydania = 2023,
                KolorOkladkiGlowny = "#1f2937",
                KolorOkladkiDodatkowy = "#0ea5e9",
                DataDodania = dzisiaj.AddDays(-2),
                Sprzedajacy = anna
            },
            new OfertaPodrecznika
            {
                Id = "oferta-5",
                Tytul = "Podstawy fizyki. Tom 1",
                Autor = "David Halliday, Robert Resnick",
                KierunekStudiow = "Fizyka",
                Przedmiot = "Fizyka ogólna",
                Semestr = 2,
                Stan = StanPodrecznika.Uzywany,
                CenaPln = 55,
                Opis = "Odkupiony od starszego rocznika, przeżył ze mną fizykę 1 i egzamin poprawkowy (zdany!). Okładka trochę wytarta, ale w środku wszystkie kartki całe i czytelne.",
                Wydawnictwo = "Wydawnictwo Naukowe PWN",
                RokWydania = 2019,
                KolorOkladkiGlowny = "#3b2f63",
                KolorOkladkiDodatkowy = "#7c3aed",
                DataDodania = dzisiaj.AddDays(-3),
                Sprzedajacy = piotr
            },
            new OfertaPodrecznika
            {
                Id = "oferta-6",
                Tytul = "Sieci komputerowe",
                Autor = "Andrew S. Tanenbaum",
                KierunekStudiow = "Informatyka",
                Przedmiot = "Sieci komputerowe",
                Semestr = 5,
                Stan = StanPodrecznika.Dobry,
                CenaPln = 85,
                Opis = "Sprzedam Tanenbauma (wydanie V). Sporo z tego było na wykładzie i wejściówkach na labkach. Stan bardzo fajny, mogę oddać osobiście na Bronowicach albo wysłać paczkomatem.",
                Wydawnictwo = "Helion",
                RokWydania = 2021,
                KolorOkladkiGlowny = "#164e63",
                KolorOkladkiDodatkowy = "#06b6d4",
                DataDodania = dzisiaj.AddDays(-4),
                Sprzedajacy = kontoMichal
            },
            new OfertaPodrecznika
            {
                Id = "oferta-7",
                Tytul = "Sztuka elektroniki. Część 1",
                Autor = "Paul Horowitz, Winfield Hill",
                KierunekStudiow = "Elektronika",
                Przedmiot = "Układy elektroniczne",
                Semestr = 3,
                Stan = StanPodrecznika.Nowy,
                CenaPln = 140,
                Opis = "Dostałem na urodziny drugi egzemplarz a już jeden mam na półce, więc ten leci na sprzedaż. Nówka sztuka jak ze sklepu, cena sporo niższa niż w księgarni.",
                Wydawnictwo = "WKŁ",
                RokWydania = 2022,
                KolorOkladkiGlowny = "#4c1d3d",
                KolorOkladkiDodatkowy = "#db2777",
                DataDodania = dzisiaj.AddDays(-5),
                Sprzedajacy = kontoSebastian
            },
            new OfertaPodrecznika
            {
                Id = "oferta-8",
                Tytul = "Systemy baz danych",
                Autor = "Ramez Elmasri, Shamkant Navathe",
                KierunekStudiow = "Informatyka",
                Przedmiot = "Bazy danych",
                Semestr = 4,
                Stan = StanPodrecznika.Uzywany,
                CenaPln = 40,
                Opis = "Fajnie opisany SQL i normalizacja pod kolokwium z baz danych. Z zewnątrz widać że była noszona, środek czysty. Oddam za czteropak... tzn. za 40 zł ;)",
                Wydawnictwo = "Helion",
                RokWydania = 2018,
                KolorOkladkiGlowny = "#264653",
                KolorOkladkiDodatkowy = "#2a9d8f",
                DataDodania = dzisiaj.AddDays(-6),
                Sprzedajacy = kontoMichal
            }
        ];

        // Przykładowe rozmowy startowe w zakładce Wiadomości
        _watkiWiadomosci =
        [
            new WatekWiadomosci
            {
                Id = "watek-1",
                OfertaId = "oferta-1",
                TytulOferty = "Analiza Matematyczna",
                CenaOfertyPln = 45,
                KupujacyId = kontoMichal.Id,
                KupujacyImieNazwisko = kontoMichal.ImieNazwisko,
                KupujacyLokalizacja = kontoMichal.Lokalizacja,
                SprzedajacyId = katarzyna.Id,
                SprzedajacyImieNazwisko = katarzyna.ImieNazwisko,
                SprzedajacyLokalizacja = katarzyna.Lokalizacja,
                NieprzeczytaneDlaUzytkownikow = [kontoMichal.Id],
                Wiadomosci =
                [
                    new WiadomoscCzatu
                    {
                        Id = "wiad-1",
                        NadawcaId = kontoMichal.Id,
                        NadawcaImieNazwisko = kontoMichal.ImieNazwisko,
                        Tresc = "Hej, aktualny jeszcze ten Gewert z analizy?",
                        DataWyslania = DateTime.Now.AddHours(-3)
                    },
                    new WiadomoscCzatu
                    {
                        Id = "wiad-2",
                        NadawcaId = katarzyna.Id,
                        NadawcaImieNazwisko = katarzyna.ImieNazwisko,
                        Tresc = "Cześć, tak! Jutro mam okienko o 11:00 to mogę podejść pod główny budynek na Podchorążych.",
                        DataWyslania = DateTime.Now.AddHours(-2)
                    }
                ]
            },
            new WatekWiadomosci
            {
                Id = "watek-2",
                OfertaId = "oferta-7",
                TytulOferty = "Sztuka elektroniki. Część 1",
                CenaOfertyPln = 140,
                KupujacyId = jakub.Id,
                KupujacyImieNazwisko = jakub.ImieNazwisko,
                KupujacyLokalizacja = jakub.Lokalizacja,
                SprzedajacyId = kontoSebastian.Id,
                SprzedajacyImieNazwisko = kontoSebastian.ImieNazwisko,
                SprzedajacyLokalizacja = kontoSebastian.Lokalizacja,
                NieprzeczytaneDlaUzytkownikow = [kontoSebastian.Id],
                Wiadomosci =
                [
                    new WiadomoscCzatu
                    {
                        Id = "wiad-3",
                        NadawcaId = jakub.Id,
                        NadawcaImieNazwisko = jakub.ImieNazwisko,
                        Tresc = "Cześć! Czy Sztuka elektroniki jest jeszcze dostępna do odbioru na Kampusie UKEN?",
                        DataWyslania = DateTime.Now.AddHours(-1)
                    }
                ]
            }
        ];
    }

    // --- Obsługa okienek pop-up z błędami walidacji i połączenia ---
    public void ZglosBladPopup(KomunikatBleduPopup blad)
    {
        BladPopupZgloszony?.Invoke(blad);
    }

    public void ZglosBladWalidacji(string opis, IEnumerable<string>? szczegoly = null, string tytul = "Uzupełnij wymagane dane")
    {
        var lista = szczegoly?
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct()
            .ToList() ?? [];

        BladPopupZgloszony?.Invoke(new KomunikatBleduPopup
        {
            Tytul = tytul,
            Opis = opis,
            KodBledu = "ERR_VALIDATION_400",
            ListaSzczegolow = lista
        });
    }

    public void ZglosBladPolaczenia(string? wykonywanaAkcja = null)
    {
        var kontekst = string.IsNullOrWhiteSpace(wykonywanaAkcja)
            ? "Nie udało się połączyć z serwerem Giełdy Podręczników."
            : $"Przerwano operację ({wykonywanaAkcja}) z powodu braku połączenia z serwerem.";

        BladPopupZgloszony?.Invoke(new KomunikatBleduPopup
        {
            Tytul = "Brak połączenia z serwerem",
            Opis = $"{kontekst} Sprawdź połączenie Wi-Fi lub dane komórkowe i spróbuj ponownie.",
            KodBledu = "ERR_NETWORK_OFFLINE",
            CzyBladPolaczenia = true,
            ListaSzczegolow =
            [
                "Serwer nie odpowiedział w wymaganym czasie lub urządzenie pracuje w trybie offline.",
                "Wpisane przez Ciebie dane w formularzu nie zostały utracone."
            ]
        });
    }

    public bool SprawdzPolaczenieLubZglosBlad(string wykonywanaAkcja)
    {
        if (!_czySymulacjaBrakuPolaczenia)
        {
            return true;
        }

        ZglosBladPolaczenia(wykonywanaAkcja);
        return false;
    }

    // --- Logowanie i wylogowywanie użytkownika ---
    public IReadOnlyList<DaneSprzedajacego> PobierzKontaTestowe()
    {
        lock (_blokada)
        {
            return _kontaStudentow
                .Where(k => _idsKontTestowych.Contains(k.Profil.Id))
                .Select(k => k.Profil)
                .ToList();
        }
    }

    public (bool Sukces, string? KomunikatBledu) Zaloguj(string email, string haslo)
    {
        var czystyEmail = email.Trim();

        lock (_blokada)
        {
            // Sprawdzamy czy takie konto już jest na liście
            var istniejaceKonto = _kontaStudentow.FirstOrDefault(k =>
                string.Equals(k.Profil.EmailUczelniany, czystyEmail, StringComparison.OrdinalIgnoreCase));

            if (istniejaceKonto.Profil is not null)
            {
                if (istniejaceKonto.Haslo != haslo)
                {
                    return (false, "Nieprawidłowy adres e-mail lub hasło.");
                }

                _zalogowanyStudent = istniejaceKonto.Profil;
            }
            else
            {
                return (false, "Nie znaleziono konta z tym adresem e-mail. Zarejestruj się, aby utworzyć konto.");
            }
        }

        StanZmieniony?.Invoke();
        return (true, null);
    }

    public (bool Sukces, string? KomunikatBledu) Zarejestruj(string imieNazwisko, string email, string haslo)
    {
        var czysteImieNazwisko = imieNazwisko?.Trim() ?? string.Empty;
        var czystyEmail = email?.Trim() ?? string.Empty;

        if (czysteImieNazwisko.Length is < 2 or > 100
            || !new EmailAddressAttribute().IsValid(czystyEmail)
            || string.IsNullOrEmpty(haslo)
            || haslo.Length < 6)
        {
            return (false, "Uzupełnij poprawnie wszystkie wymagane pola.");
        }

        DaneSprzedajacego noweKonto;
        lock (_blokada)
        {
            if (_kontaStudentow.Any(k => string.Equals(k.Profil.EmailUczelniany, czystyEmail, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, "Konto z tym adresem e-mail już istnieje.");
            }

            noweKonto = new DaneSprzedajacego
            {
                Id = $"student-{Guid.NewGuid():N}"[..14],
                ImieNazwisko = czysteImieNazwisko,
                EmailUczelniany = czystyEmail,
                DataDolaczeniaOpis = DateTime.Now.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("pl-PL")),
                Lokalizacja = "Kraków",
                SredniaOcena = 5.0,
                LiczbaOgloszen = 0
            };

            _kontaStudentow.Add((noweKonto, haslo));
            _zalogowanyStudent = noweKonto;
        }

        StanZmieniony?.Invoke();
        return (true, null);
    }

    public void Wyloguj()
    {
        lock (_blokada)
        {
            _zalogowanyStudent = null;
        }

        StanZmieniony?.Invoke();
    }

    public bool CzyOfertaNalezyDoZalogowanego(OfertaPodrecznika oferta)
    {
        var uzytkownik = _zalogowanyStudent;
        return uzytkownik is not null && oferta.Sprzedajacy.Id == uzytkownik.Id;
    }

    // --- Pobieranie i filtrowanie książek ---
    public IReadOnlyList<OfertaPodrecznika> PobierzOferty(FiltrOfert? filtr = null)
    {
        lock (_blokada)
        {
            IEnumerable<OfertaPodrecznika> zapytanie = _oferty;

            if (filtr is not null)
            {
                // Szukanie po wpisanym tekście (tytuł, autor, kierunek albo przedmiot)
                if (!string.IsNullOrWhiteSpace(filtr.FrazaWyszukiwania))
                {
                    var fraza = filtr.FrazaWyszukiwania.Trim();
                    zapytanie = zapytanie.Where(o =>
                        o.Tytul.Contains(fraza, StringComparison.OrdinalIgnoreCase)
                        || o.Autor.Contains(fraza, StringComparison.OrdinalIgnoreCase)
                        || o.KierunekStudiow.Contains(fraza, StringComparison.OrdinalIgnoreCase)
                        || o.Przedmiot.Contains(fraza, StringComparison.OrdinalIgnoreCase));
                }

                // Filtr po kierunku
                if (!string.IsNullOrWhiteSpace(filtr.KierunekStudiow)
                    && !string.Equals(filtr.KierunekStudiow, FiltrOfert.OpcjaWszystkieKierunki, StringComparison.OrdinalIgnoreCase))
                {
                    zapytanie = zapytanie.Where(o =>
                        string.Equals(o.KierunekStudiow, filtr.KierunekStudiow, StringComparison.OrdinalIgnoreCase));
                }

                // Filtr po roku studiów (z wersji na telefon)
                if (filtr.RokStudiow.HasValue)
                {
                    zapytanie = zapytanie.Where(o => o.RokStudiow == filtr.RokStudiow.Value);
                }

                // Filtr po widełkach cenowych
                zapytanie = zapytanie.Where(o => o.CenaPln >= filtr.CenaMinimalna && o.CenaPln <= filtr.CenaMaksymalna);

                // Filtr po stanie książki
                if (filtr.WybranyStan.HasValue)
                {
                    zapytanie = zapytanie.Where(o => o.Stan == filtr.WybranyStan.Value);
                }

                // Sortowanie listy
                zapytanie = filtr.Sortowanie switch
                {
                    OpcjaSortowaniaOfert.CenaRosnaco => zapytanie.OrderBy(o => o.CenaPln),
                    OpcjaSortowaniaOfert.CenaMalejaco => zapytanie.OrderByDescending(o => o.CenaPln),
                    OpcjaSortowaniaOfert.NajwyzszaOcenaSprzedajacego => zapytanie.OrderByDescending(o => o.Sprzedajacy.SredniaOcena),
                    _ => zapytanie.OrderByDescending(o => o.DataDodania)
                };
            }

            return zapytanie.ToList();
        }
    }

    public IReadOnlyList<OfertaPodrecznika> PobierzMojeOferty()
    {
        lock (_blokada)
        {
            if (_zalogowanyStudent is null)
            {
                return [];
            }

            return _oferty
                .Where(o => o.Sprzedajacy.Id == _zalogowanyStudent.Id)
                .OrderByDescending(o => o.DataDodania)
                .ToList();
        }
    }

    public OfertaPodrecznika? PobierzOfertePoId(string id)
    {
        lock (_blokada)
        {
            return _oferty.FirstOrDefault(o => o.Id == id);
        }
    }

    // --- Dodawanie nowej książki, usuwanie i rezerwacja ---
    public OfertaPodrecznika DodajOferte(DaneNowejOferty nowaOferta)
    {
        var sprzedajacy = _zalogowanyStudent
            ?? throw new InvalidOperationException("Trzeba być zalogowanym, żeby wystawić książkę.");

        // Kolory okładki zależnie od wybranego kierunku
        var koloryOkladki = nowaOferta.KierunekStudiow switch
        {
            "Fizyka" => ("#17484f", "#2d7d84"),
            "Informatyka" => ("#1e3a5f", "#3b82f6"),
            "Matematyka" => ("#214e4b", "#34a0a4"),
            "Elektronika" => ("#4c1d3d", "#db2777"),
            "Automatyka i Robotyka" => ("#312e81", "#6366f1"),
            _ => ("#1f2937", "#0ea5e9")
        };

        var utworzonaOferta = new OfertaPodrecznika
        {
            Id = $"oferta-{Guid.NewGuid():N}"[..15],
            Tytul = nowaOferta.Tytul.Trim(),
            Autor = nowaOferta.Autor.Trim(),
            KierunekStudiow = nowaOferta.KierunekStudiow,
            Przedmiot = nowaOferta.Przedmiot.Trim(),
            Semestr = nowaOferta.Semestr,
            Stan = nowaOferta.Stan,
            CenaPln = nowaOferta.CenaPln ?? 45m,
            Opis = nowaOferta.Opis.Trim(),
            Wydawnictwo = string.IsNullOrWhiteSpace(nowaOferta.Wydawnictwo)
                ? "Wydawnictwo Naukowe"
                : nowaOferta.Wydawnictwo.Trim(),
            RokWydania = nowaOferta.RokWydania,
            KolorOkladkiGlowny = koloryOkladki.Item1,
            KolorOkladkiDodatkowy = koloryOkladki.Item2,
            WlasneZdjecieOkladkiDataUrl = nowaOferta.WlasneZdjecieOkladkiDataUrl,
            DataDodania = DateTime.Now,
            Sprzedajacy = sprzedajacy
        };

        lock (_blokada)
        {
            _oferty.Insert(0, utworzonaOferta);
        }

        StanZmieniony?.Invoke();
        PowiadomienieDodane?.Invoke($"Dodano nową książkę: „{utworzonaOferta.Tytul}”.");
        return utworzonaOferta;
    }

    public void UsunOferte(string id)
    {
        OfertaPodrecznika? usunietaOferta = null;
        lock (_blokada)
        {
            if (_zalogowanyStudent is null)
            {
                return;
            }

            usunietaOferta = _oferty.FirstOrDefault(o => o.Id == id && o.Sprzedajacy.Id == _zalogowanyStudent.Id);
            if (usunietaOferta is not null)
            {
                _oferty.Remove(usunietaOferta);
            }
        }

        StanZmieniony?.Invoke();
        if (usunietaOferta is not null)
        {
            PowiadomienieDodane?.Invoke($"Usunięto ofertę: „{usunietaOferta.Tytul}”.");
        }
    }

    public bool ZarezerwujOferte(string id)
    {
        string tytulOferty;
        lock (_blokada)
        {
            var oferta = _oferty.FirstOrDefault(o => o.Id == id);
            if (oferta is null || oferta.CzyZarezerwowana)
            {
                return false;
            }

            oferta.CzyZarezerwowana = true;
            tytulOferty = oferta.Tytul;
        }

        StanZmieniony?.Invoke();
        PowiadomienieDodane?.Invoke($"Zarezerwowano książkę: „{tytulOferty}”.");
        return true;
    }

    // --- Wiadomości i wątki czatu ---
    public IReadOnlyList<WatekWiadomosci> PobierzWatkiWiadomosci()
    {
        lock (_blokada)
        {
            if (_zalogowanyStudent is null)
            {
                return [];
            }

            return _watkiWiadomosci
                .Where(w => w.CzyUczestniczy(_zalogowanyStudent.Id))
                .OrderByDescending(w => w.Wiadomosci.LastOrDefault()?.DataWyslania ?? DateTime.MinValue)
                .ToList();
        }
    }

    public int PobierzLiczbeNieprzeczytanych()
    {
        lock (_blokada)
        {
            if (_zalogowanyStudent is null)
            {
                return 0;
            }

            return _watkiWiadomosci.Count(w =>
                w.CzyUczestniczy(_zalogowanyStudent.Id)
                && w.CzyMaNieprzeczytaneDla(_zalogowanyStudent.Id));
        }
    }

    public WatekWiadomosci WyslijWiadomoscDoOferty(string ofertaId, string trescWiadomosci)
    {
        WatekWiadomosci watek;
        lock (_blokada)
        {
            var nadawca = _zalogowanyStudent
                ?? throw new InvalidOperationException("Musisz być zalogowany, żeby wysłać wiadomość.");
            var oferta = _oferty.FirstOrDefault(o => o.Id == ofertaId)
                ?? throw new InvalidOperationException("Nie znaleziono tej oferty.");

            // Szukamy rozmowy dla tej konkretnej oferty i tej pary studentów (kupujący <-> sprzedający)
            watek = _watkiWiadomosci.FirstOrDefault(w =>
                    w.OfertaId == ofertaId && w.KupujacyId == nadawca.Id)
                ?? UtworzNowyWatekBezBlokady(oferta, nadawca);

            watek.Wiadomosci.Add(new WiadomoscCzatu
            {
                Id = $"wiad-{Guid.NewGuid():N}"[..12],
                NadawcaId = nadawca.Id,
                NadawcaImieNazwisko = nadawca.ImieNazwisko,
                Tresc = trescWiadomosci.Trim(),
                DataWyslania = DateTime.Now
            });

            watek.NieprzeczytaneDlaUzytkownikow.Remove(nadawca.Id);
            var odbiorcaId = watek.PobierzIdRozmowcy(nadawca.Id);
            if (!string.IsNullOrWhiteSpace(odbiorcaId) && odbiorcaId != nadawca.Id)
            {
                watek.NieprzeczytaneDlaUzytkownikow.Add(odbiorcaId);
            }
        }

        StanZmieniony?.Invoke();
        return watek;
    }

    public void WyslijWiadomoscWWatku(string watekId, string trescWiadomosci)
    {
        if (string.IsNullOrWhiteSpace(trescWiadomosci))
        {
            return;
        }

        lock (_blokada)
        {
            var nadawca = _zalogowanyStudent;
            if (nadawca is null)
            {
                return;
            }

            var watek = _watkiWiadomosci.FirstOrDefault(w => w.Id == watekId && w.CzyUczestniczy(nadawca.Id));
            if (watek is null)
            {
                return;
            }

            watek.Wiadomosci.Add(new WiadomoscCzatu
            {
                Id = $"wiad-{Guid.NewGuid():N}"[..12],
                NadawcaId = nadawca.Id,
                NadawcaImieNazwisko = nadawca.ImieNazwisko,
                Tresc = trescWiadomosci.Trim(),
                DataWyslania = DateTime.Now
            });

            watek.NieprzeczytaneDlaUzytkownikow.Remove(nadawca.Id);
            var odbiorcaId = watek.PobierzIdRozmowcy(nadawca.Id);
            if (!string.IsNullOrWhiteSpace(odbiorcaId) && odbiorcaId != nadawca.Id)
            {
                watek.NieprzeczytaneDlaUzytkownikow.Add(odbiorcaId);
            }
        }

        StanZmieniony?.Invoke();
    }

    public void OznaczWatekJakoPrzeczytany(string watekId)
    {
        var czyZmieniono = false;
        lock (_blokada)
        {
            if (_zalogowanyStudent is null)
            {
                return;
            }

            var watek = _watkiWiadomosci.FirstOrDefault(w => w.Id == watekId);
            if (watek is not null && watek.NieprzeczytaneDlaUzytkownikow.Remove(_zalogowanyStudent.Id))
            {
                czyZmieniono = true;
            }
        }

        if (czyZmieniono)
        {
            StanZmieniony?.Invoke();
        }
    }

    private WatekWiadomosci UtworzNowyWatekBezBlokady(OfertaPodrecznika oferta, DaneSprzedajacego kupujacy)
    {
        var watek = new WatekWiadomosci
        {
            Id = $"watek-{Guid.NewGuid():N}"[..14],
            OfertaId = oferta.Id,
            TytulOferty = oferta.Tytul,
            CenaOfertyPln = oferta.CenaPln,
            KupujacyId = kupujacy.Id,
            KupujacyImieNazwisko = kupujacy.ImieNazwisko,
            KupujacyLokalizacja = kupujacy.Lokalizacja,
            SprzedajacyId = oferta.Sprzedajacy.Id,
            SprzedajacyImieNazwisko = oferta.Sprzedajacy.ImieNazwisko,
            SprzedajacyLokalizacja = oferta.Sprzedajacy.Lokalizacja
        };
        _watkiWiadomosci.Insert(0, watek);
        return watek;
    }
}
