using GieldaPodrecznikow.Shared.Models;

namespace GieldaPodrecznikow.Shared.Services;

public sealed class MarketplaceService : IMarketplaceService
{
    private readonly object _syncRoot = new();
    private readonly List<BookOffer> _offers;
    private readonly List<MessageThread> _threads;

    public event Action? OnChanged;

    public SellerInfo CurrentUser { get; } = new()
    {
        Id = "user-current",
        Name = "Michał Skowroński",
        JoinedDateLabel = "październik 2023",
        Location = "Wrocław",
        Rating = 4.9,
        ListingsCount = 3
    };

    public IReadOnlyList<string> AvailableFieldsOfStudy { get; } =
    [
        "Informatyka",
        "Fizyka",
        "Matematyka",
        "Elektronika",
        "Automatyka i Robotyka",
        "Zarządzanie"
    ];

    public MarketplaceService()
    {
        var katarzyna = new SellerInfo
        {
            Id = "seller-1",
            Name = "Katarzyna Kowalska",
            JoinedDateLabel = "styczeń 2022",
            Location = "Wrocław",
            Rating = 4.8,
            ListingsCount = 14
        };

        var jakub = new SellerInfo
        {
            Id = "seller-2",
            Name = "Jakub Nowak",
            JoinedDateLabel = "październik 2021",
            Location = "Wrocław (Kampus PWr)",
            Rating = 4.9,
            ListingsCount = 9
        };

        var anna = new SellerInfo
        {
            Id = "seller-3",
            Name = "Anna Zielińska",
            JoinedDateLabel = "marzec 2023",
            Location = "Kraków",
            Rating = 4.7,
            ListingsCount = 6
        };

        var piotr = new SellerInfo
        {
            Id = "seller-4",
            Name = "Piotr Wiśniewski",
            JoinedDateLabel = "wrzesień 2022",
            Location = "Poznań",
            Rating = 4.6,
            ListingsCount = 11
        };

        var today = DateTime.Today;

        _offers =
        [
            new BookOffer
            {
                Id = "offer-1",
                Title = "Analiza Matematyczna",
                Author = "Michał Gewert",
                FieldOfStudy = "Fizyka",
                Subject = "Fizyka",
                Semester = 3,
                Condition = BookCondition.Dobry,
                PricePln = 45,
                Description = "Sprzedam podręcznik w bardzo dobrym stanie, mało używany. Rok wydania 2021. Odbiór osobisty we Wrocławiu lub wysyłka.",
                Publisher = "GiS / Springer",
                PublicationYear = 2021,
                CoverAccent = "#17484f",
                CoverSecondaryAccent = "#2d7d84",
                CreatedAt = today,
                Seller = katarzyna
            },
            new BookOffer
            {
                Id = "offer-2",
                Title = "Wprowadzenie do algorytmów",
                Author = "Thomas H. Cormen",
                FieldOfStudy = "Informatyka",
                Subject = "Algorytmy i struktury danych",
                Semester = 3,
                Condition = BookCondition.Dobry,
                PricePln = 120,
                Description = "Klasyczne wydanie PWN, twarda oprawa. Brak podkreśleń w tekście, lekkie ślady użytkowania na rogach okładki. Możliwy odbiór przy placu Grunwaldzkim.",
                Publisher = "Wydawnictwo Naukowe PWN",
                PublicationYear = 2020,
                CoverAccent = "#1e3a5f",
                CoverSecondaryAccent = "#3b82f6",
                CreatedAt = today.AddDays(-1),
                Seller = jakub
            },
            new BookOffer
            {
                Id = "offer-3",
                Title = "Algebra liniowa 1. Definicje, twierdzenia, wzory",
                Author = "Teresa Jurlewicz, Zbigniew Skoczylas",
                FieldOfStudy = "Matematyka",
                Subject = "Algebra liniowa",
                Semester = 1,
                Condition = BookCondition.Dobry,
                PricePln = 35,
                Description = "Niezastąpiony podręcznik na pierwszy semestr studiów technicznych. Czysty egzemplarz z ołówkowymi notatkami na 2 stronach.",
                Publisher = "Oficyna Wydawnicza GiS",
                PublicationYear = 2022,
                CoverAccent = "#214e4b",
                CoverSecondaryAccent = "#34a0a4",
                CreatedAt = today.AddDays(-1),
                Seller = katarzyna
            },
            new BookOffer
            {
                Id = "offer-4",
                Title = "Czysty kod. Podręcznik dobrego programisty",
                Author = "Robert C. Martin",
                FieldOfStudy = "Informatyka",
                Subject = "Inżynieria oprogramowania",
                Semester = 4,
                Condition = BookCondition.Nowy,
                PricePln = 68,
                Description = "Książka kupiona w zeszłym semestrze, praktycznie nieotwierana (korzystałem z wersji e-book). Stan idealny, bez zagięć.",
                Publisher = "Helion",
                PublicationYear = 2023,
                CoverAccent = "#1f2937",
                CoverSecondaryAccent = "#0ea5e9",
                CreatedAt = today.AddDays(-2),
                Seller = anna
            },
            new BookOffer
            {
                Id = "offer-5",
                Title = "Podstawy fizyki. Tom 1",
                Author = "David Halliday, Robert Resnick",
                FieldOfStudy = "Fizyka",
                Subject = "Fizyka ogólna",
                Semester = 2,
                Condition = BookCondition.Uzywany,
                PricePln = 55,
                Description = "Używany przez dwa semestry, grzbiet cały, wszystkie strony kompletne. Świetny do przygotowania do egzaminu z mechaniki.",
                Publisher = "Wydawnictwo Naukowe PWN",
                PublicationYear = 2019,
                CoverAccent = "#3b2f63",
                CoverSecondaryAccent = "#7c3aed",
                CreatedAt = today.AddDays(-3),
                Seller = piotr
            },
            new BookOffer
            {
                Id = "offer-6",
                Title = "Sieci komputerowe",
                Author = "Andrew S. Tanenbaum",
                FieldOfStudy = "Informatyka",
                Subject = "Sieci komputerowe",
                Semester = 5,
                Condition = BookCondition.Dobry,
                PricePln = 85,
                Description = "Wydanie piąte, stan bardzo dobry. Pomogła zdać laboratoria i egzamin z sieci. Wysyłka Paczkomatem w 24h lub odbiór we Wrocławiu.",
                Publisher = "Helion",
                PublicationYear = 2021,
                CoverAccent = "#164e63",
                CoverSecondaryAccent = "#06b6d4",
                CreatedAt = today.AddDays(-4),
                Seller = CurrentUser,
                IsOwnedByCurrentUser = true
            },
            new BookOffer
            {
                Id = "offer-7",
                Title = "Sztuka elektroniki. Część 1",
                Author = "Paul Horowitz, Winfield Hill",
                FieldOfStudy = "Elektronika",
                Subject = "Układy elektroniczne",
                Semester = 3,
                Condition = BookCondition.Nowy,
                PricePln = 140,
                Description = "Biblia każdego studenta elektroniki i automatyki. Egzemplarz w stanie sklepowym, kupiony jako prezent, a miałem już swój.",
                Publisher = "WKŁ",
                PublicationYear = 2022,
                CoverAccent = "#4c1d3d",
                CoverSecondaryAccent = "#db2777",
                CreatedAt = today.AddDays(-5),
                Seller = jakub
            },
            new BookOffer
            {
                Id = "offer-8",
                Title = "Systemy baz danych",
                Author = "Ramez Elmasri, Shamkant Navathe",
                FieldOfStudy = "Informatyka",
                Subject = "Bazy danych",
                Semester = 4,
                Condition = BookCondition.Uzywany,
                PricePln = 40,
                Description = "Widoczne ślady czytania na okładce, w środku czysta. Bardzo dobrze wytłumaczona normalizacja i SQL.",
                Publisher = "Helion",
                PublicationYear = 2018,
                CoverAccent = "#264653",
                CoverSecondaryAccent = "#2a9d8f",
                CreatedAt = today.AddDays(-6),
                Seller = CurrentUser,
                IsOwnedByCurrentUser = true
            }
        ];

        _threads =
        [
            new MessageThread
            {
                Id = "thread-1",
                OfferId = "offer-1",
                OfferTitle = "Analiza Matematyczna",
                OfferPricePln = 45,
                CounterpartyName = katarzyna.Name,
                CounterpartyLocation = katarzyna.Location,
                HasUnread = true,
                Messages =
                [
                    new ChatMessage
                    {
                        Id = "msg-1",
                        SenderName = CurrentUser.Name,
                        IsFromCurrentUser = true,
                        Content = "Cześć! Czy podręcznik z Analizy Matematycznej jest jeszcze aktualny?",
                        SentAt = DateTime.Now.AddHours(-3)
                    },
                    new ChatMessage
                    {
                        Id = "msg-2",
                        SenderName = katarzyna.Name,
                        IsFromCurrentUser = false,
                        Content = "Hej, tak, nadal aktualny! Mogę go przynieść jutro pod budynek C-13 albo wysłać Paczkomatem.",
                        SentAt = DateTime.Now.AddHours(-2)
                    }
                ]
            }
        ];
    }

    public IReadOnlyList<BookOffer> GetOffers(OfferFilter? filter = null)
    {
        lock (_syncRoot)
        {
            IEnumerable<BookOffer> query = _offers;

            if (filter is not null)
            {
                if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
                {
                    var term = filter.SearchQuery.Trim();
                    query = query.Where(o =>
                        o.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                        || o.Author.Contains(term, StringComparison.OrdinalIgnoreCase)
                        || o.FieldOfStudy.Contains(term, StringComparison.OrdinalIgnoreCase)
                        || o.Subject.Contains(term, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(filter.FieldOfStudy)
                    && !string.Equals(filter.FieldOfStudy, OfferFilter.AllFieldsOption, StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(o =>
                        string.Equals(o.FieldOfStudy, filter.FieldOfStudy, StringComparison.OrdinalIgnoreCase));
                }

                if (filter.StudyYear.HasValue)
                {
                    query = query.Where(o => o.StudyYear == filter.StudyYear.Value);
                }

                query = query.Where(o => o.PricePln >= filter.MinPrice && o.PricePln <= filter.MaxPrice);

                if (filter.Condition.HasValue)
                {
                    query = query.Where(o => o.Condition == filter.Condition.Value);
                }

                query = filter.SortBy switch
                {
                    OfferSortOption.PriceAscending => query.OrderBy(o => o.PricePln),
                    OfferSortOption.PriceDescending => query.OrderByDescending(o => o.PricePln),
                    OfferSortOption.HighestSellerRating => query.OrderByDescending(o => o.Seller.Rating),
                    _ => query.OrderByDescending(o => o.CreatedAt)
                };
            }

            return query.ToList();
        }
    }

    public IReadOnlyList<BookOffer> GetMyOffers()
    {
        lock (_syncRoot)
        {
            return _offers.Where(o => o.IsOwnedByCurrentUser)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
        }
    }

    public BookOffer? GetOfferById(string id)
    {
        lock (_syncRoot)
        {
            return _offers.FirstOrDefault(o => o.Id == id);
        }
    }

    public BookOffer AddOffer(NewOfferInput input)
    {
        var palette = input.FieldOfStudy switch
        {
            "Fizyka" => ("#17484f", "#2d7d84"),
            "Informatyka" => ("#1e3a5f", "#3b82f6"),
            "Matematyka" => ("#214e4b", "#34a0a4"),
            "Elektronika" => ("#4c1d3d", "#db2777"),
            "Automatyka i Robotyka" => ("#312e81", "#6366f1"),
            _ => ("#1f2937", "#0ea5e9")
        };

        var newOffer = new BookOffer
        {
            Id = $"offer-{Guid.NewGuid():N}"[..14],
            Title = input.Title.Trim(),
            Author = input.Author.Trim(),
            FieldOfStudy = input.FieldOfStudy,
            Subject = input.Subject.Trim(),
            Semester = input.Semester,
            Condition = input.Condition,
            PricePln = input.PricePln ?? 45m,
            Description = input.Description.Trim(),
            Publisher = string.IsNullOrWhiteSpace(input.Publisher) ? "Wydawnictwo Naukowe" : input.Publisher.Trim(),
            PublicationYear = input.PublicationYear,
            CoverAccent = palette.Item1,
            CoverSecondaryAccent = palette.Item2,
            CustomCoverDataUrl = input.CustomCoverDataUrl,
            CreatedAt = DateTime.Now,
            Seller = CurrentUser,
            IsOwnedByCurrentUser = true
        };

        lock (_syncRoot)
        {
            _offers.Insert(0, newOffer);
        }

        OnChanged?.Invoke();
        return newOffer;
    }

    public void DeleteOffer(string id)
    {
        lock (_syncRoot)
        {
            _offers.RemoveAll(o => o.Id == id && o.IsOwnedByCurrentUser);
        }

        OnChanged?.Invoke();
    }

    public bool ReserveOffer(string id)
    {
        lock (_syncRoot)
        {
            var offer = _offers.FirstOrDefault(o => o.Id == id);
            if (offer is null || offer.IsReserved)
            {
                return false;
            }

            offer.IsReserved = true;
        }

        OnChanged?.Invoke();
        return true;
    }

    public IReadOnlyList<MessageThread> GetMessageThreads()
    {
        lock (_syncRoot)
        {
            return _threads
                .OrderByDescending(t => t.Messages.LastOrDefault()?.SentAt ?? DateTime.MinValue)
                .ToList();
        }
    }

    public int GetUnreadMessagesCount()
    {
        lock (_syncRoot)
        {
            return _threads.Count(t => t.HasUnread);
        }
    }

    public MessageThread SendMessageForOffer(string offerId, string messageText)
    {
        MessageThread thread;
        lock (_syncRoot)
        {
            var offer = _offers.FirstOrDefault(o => o.Id == offerId)
                ?? throw new InvalidOperationException("Nie znaleziono wybranej oferty.");

            thread = _threads.FirstOrDefault(t => t.OfferId == offerId)
                ?? CreateThreadUnsafe(offer);

            thread.Messages.Add(new ChatMessage
            {
                Id = $"msg-{Guid.NewGuid():N}"[..12],
                SenderName = CurrentUser.Name,
                IsFromCurrentUser = true,
                Content = messageText.Trim(),
                SentAt = DateTime.Now
            });
            thread.HasUnread = false;
        }

        OnChanged?.Invoke();
        return thread;
    }

    public void SendMessageToThread(string threadId, string messageText)
    {
        if (string.IsNullOrWhiteSpace(messageText))
        {
            return;
        }

        lock (_syncRoot)
        {
            var thread = _threads.FirstOrDefault(t => t.Id == threadId);
            if (thread is null)
            {
                return;
            }

            thread.Messages.Add(new ChatMessage
            {
                Id = $"msg-{Guid.NewGuid():N}"[..12],
                SenderName = CurrentUser.Name,
                IsFromCurrentUser = true,
                Content = messageText.Trim(),
                SentAt = DateTime.Now
            });
            thread.HasUnread = false;
        }

        OnChanged?.Invoke();
    }

    public void MarkThreadAsRead(string threadId)
    {
        var changed = false;
        lock (_syncRoot)
        {
            var thread = _threads.FirstOrDefault(t => t.Id == threadId);
            if (thread is not null && thread.HasUnread)
            {
                thread.HasUnread = false;
                changed = true;
            }
        }

        if (changed)
        {
            OnChanged?.Invoke();
        }
    }

    private MessageThread CreateThreadUnsafe(BookOffer offer)
    {
        var thread = new MessageThread
        {
            Id = $"thread-{Guid.NewGuid():N}"[..14],
            OfferId = offer.Id,
            OfferTitle = offer.Title,
            OfferPricePln = offer.PricePln,
            CounterpartyName = offer.Seller.Name,
            CounterpartyLocation = offer.Seller.Location,
            HasUnread = false
        };
        _threads.Insert(0, thread);
        return thread;
    }
}
