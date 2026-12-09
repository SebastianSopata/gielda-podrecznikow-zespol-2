using System.ComponentModel.DataAnnotations;

namespace GieldaPodrecznikow.Shared.Modele;

// Dane wpisywane w formularzu logowania (/logowanie) + prosta walidacja pól
public sealed class DaneLogowania
{
    // E-mail studenta
    [Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Wpisz poprawny adres e-mail (np. s180070@student.uken.krakow.pl).")]
    public string Email { get; set; } = string.Empty;

    // Hasło do konta
    [Required(ErrorMessage = "Podaj hasło.")]
    [MinLength(6, ErrorMessage = "Hasło musi mieć przynajmniej 6 znaków.")]
    public string Haslo { get; set; } = string.Empty;

    // Checkbox "zapamiętaj mnie"
    public bool ZapamietajSesje { get; set; } = true;
}
