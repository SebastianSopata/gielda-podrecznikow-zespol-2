namespace GieldaPodrecznikow.Shared.Models;

public enum OfferSortOption
{
    Newest,
    PriceAscending,
    PriceDescending,
    HighestSellerRating
}

public sealed class OfferFilter
{
    public const string AllFieldsOption = "Wszystkie";

    public string SearchQuery { get; set; } = string.Empty;
    public string FieldOfStudy { get; set; } = AllFieldsOption;
    public int? StudyYear { get; set; }
    public decimal MinPrice { get; set; } = 0;
    public decimal MaxPrice { get; set; } = 200;
    public BookCondition? Condition { get; set; }
    public OfferSortOption SortBy { get; set; } = OfferSortOption.Newest;

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(SearchQuery)
        || !string.Equals(FieldOfStudy, AllFieldsOption, StringComparison.OrdinalIgnoreCase)
        || StudyYear.HasValue
        || MinPrice > 0
        || MaxPrice < 200
        || Condition.HasValue
        || SortBy != OfferSortOption.Newest;

    public void Reset()
    {
        SearchQuery = string.Empty;
        FieldOfStudy = AllFieldsOption;
        StudyYear = null;
        MinPrice = 0;
        MaxPrice = 200;
        Condition = null;
        SortBy = OfferSortOption.Newest;
    }
}
