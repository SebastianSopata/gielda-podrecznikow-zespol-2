using System.ComponentModel.DataAnnotations;

namespace GieldaPodrecznikow.Shared.Modele;

// Dane wpisywane w formularzu rejestracji nowego konta (/logowanie) + walidacja pól
public sealed class DaneRejestracji
{
    // Imię i nazwisko studenta
    [Required(ErrorMessage = "Podaj imię i nazwisko.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Imię i nazwisko musi mieć od 2 do 100 znaków.")]
    public string ImieNazwisko { get; set; } = string.Empty;

    // E-mail studenta
    [Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Wpisz poprawny adres e-mail (np. s180070@student.uken.krakow.pl).")]
    public string Email { get; set; } = string.Empty;

    // Hasło do konta
    [Required(ErrorMessage = "Podaj hasło.")]
    [MinLength(6, ErrorMessage = "Hasło musi mieć przynajmniej 6 znaków.")]
    public string Haslo { get; set; } = string.Empty;

    // Powtórzenie hasła dla pewności, że nie ma literówki
    [Required(ErrorMessage = "Powtórz hasło.")]
    [Compare(nameof(Haslo), ErrorMessage = "Podane hasła muszą być takie same.")]
    public string PotwierdzenieHasla { get; set; } = string.Empty;
}
