using System.ComponentModel.DataAnnotations;

namespace GieldaPodrecznikow.Shared.Models;

public sealed class NewOfferInput
{
    [Required(ErrorMessage = "Podaj tytuł podręcznika.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Tytuł musi mieć od 3 do 120 znaków.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj imię i nazwisko autora.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa autora musi mieć od 3 do 100 znaków.")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Wybierz kierunek studiów.")]
    public string FieldOfStudy { get; set; } = "Informatyka";

    [Required(ErrorMessage = "Podaj nazwę przedmiotu (np. Analiza Matematyczna, Fizyka).")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Nazwa przedmiotu musi mieć od 2 do 80 znaków.")]
    public string Subject { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Semestr musi być liczbą od 1 do 10.")]
    public int Semester { get; set; } = 1;

    [Required(ErrorMessage = "Podaj cenę w złotych.")]
    [Range(5, 500, ErrorMessage = "Cena powinna mieścić się w przedziale od 5 do 500 PLN.")]
    public decimal? PricePln { get; set; } = 45;

    [Required(ErrorMessage = "Wybierz stan podręcznika.")]
    public BookCondition Condition { get; set; } = BookCondition.Dobry;

    [Required(ErrorMessage = "Dodaj krótki opis stanu książki i formy odbioru.")]
    [StringLength(600, MinimumLength = 15, ErrorMessage = "Opis powinien zawierać co najmniej 15 znaków.")]
    public string Description { get; set; } = string.Empty;

    public string Publisher { get; set; } = "Wydawnictwo Naukowe";

    [Range(1990, 2027, ErrorMessage = "Podaj poprawny rok wydania (1990–2027).")]
    public int PublicationYear { get; set; } = 2023;

    public string? CustomCoverDataUrl { get; set; }
}
