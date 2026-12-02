namespace GieldaPodrecznikow.Shared.Models;

public sealed class SellerInfo
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string JoinedDateLabel { get; init; }
    public required string Location { get; init; }
    public required double Rating { get; init; }
    public required int ListingsCount { get; init; }
    public string Initials => string.Concat(
        Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(part => char.ToUpperInvariant(part[0])));
}
