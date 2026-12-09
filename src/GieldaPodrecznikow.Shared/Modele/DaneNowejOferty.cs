using System.ComponentModel.DataAnnotations;

namespace GieldaPodrecznikow.Shared.Modele;

// Pola formularza dodawania nowej książki razem z walidacją (komunikaty pokazują się pod polami)
public sealed class DaneNowejOferty
{
    // Tytuł i autor książki
    [Required(ErrorMessage = "Podaj tytuł podręcznika.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Tytuł musi mieć od 3 do 120 znaków.")]
    public string Tytul { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj imię i nazwisko autora.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa autora musi mieć od 3 do 100 znaków.")]
    public string Autor { get; set; } = string.Empty;

    // Kierunek, przedmiot i semestr
    [Required(ErrorMessage = "Wybierz kierunek studiów.")]
    public string KierunekStudiow { get; set; } = "Informatyka";

    [Required(ErrorMessage = "Podaj nazwę przedmiotu (np. Analiza Matematyczna, Fizyka).")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Nazwa przedmiotu musi mieć od 2 do 80 znaków.")]
    public string Przedmiot { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Semestr musi być liczbą od 1 do 10.")]
    public int Semestr { get; set; } = 1;

    // Cena, stan i opis od sprzedającego
    [Required(ErrorMessage = "Podaj cenę w złotych.")]
    [Range(5, 500, ErrorMessage = "Cena powinna mieścić się w przedziale od 5 do 500 PLN.")]
    public decimal? CenaPln { get; set; } = 45;

    [Required(ErrorMessage = "Wybierz stan podręcznika.")]
    public StanPodrecznika Stan { get; set; } = StanPodrecznika.Dobry;

    [Required(ErrorMessage = "Napisz krótko w jakim stanie jest książka i jak można ją odebrać.")]
    [StringLength(600, MinimumLength = 15, ErrorMessage = "Opis jest za krótki (wpisz min. 15 znaków).")]
    public string Opis { get; set; } = string.Empty;

    // Dodatkowe dane i opcjonalne zdjęcie okładki
    public string Wydawnictwo { get; set; } = "Wydawnictwo Naukowe";

    [Range(1990, 2027, ErrorMessage = "Podaj poprawny rok wydania (1990–2027).")]
    public int RokWydania { get; set; } = 2023;

    public string? WlasneZdjecieOkladkiDataUrl { get; set; }
}
