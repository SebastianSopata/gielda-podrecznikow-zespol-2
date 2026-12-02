namespace GieldaPodrecznikow.Shared.Models;

public sealed class BookOffer
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required string FieldOfStudy { get; init; }
    public required string Subject { get; init; }
    public required int Semester { get; init; }
    public int StudyYear => (Semester + 1) / 2;
    public required BookCondition Condition { get; init; }
    public required decimal PricePln { get; init; }
    public required string Description { get; init; }
    public required string Publisher { get; init; }
    public required int PublicationYear { get; init; }
    public required string CoverAccent { get; init; }
    public required string CoverSecondaryAccent { get; init; }
    public string? CustomCoverDataUrl { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required SellerInfo Seller { get; init; }
    public bool IsOwnedByCurrentUser { get; init; }
    public bool IsReserved { get; set; }

    public string FacultyAndSemesterLabel => $"{Subject}, Semestr {Semester}";

    public string RelativeDateLabel
    {
        get
        {
            var days = (DateTime.Today - CreatedAt.Date).Days;
            return days switch
            {
                <= 0 => "Dzisiaj",
                1 => "Wczoraj",
                < 7 => $"{days} dni temu",
                _ => CreatedAt.ToString("dd.MM.yyyy")
            };
        }
    }
}
