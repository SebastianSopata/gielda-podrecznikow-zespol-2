namespace GieldaPodrecznikow.Shared.Models;

public sealed class ChatMessage
{
    public required string Id { get; init; }
    public required string SenderName { get; init; }
    public required bool IsFromCurrentUser { get; init; }
    public required string Content { get; init; }
    public required DateTime SentAt { get; init; }
}

public sealed class MessageThread
{
    public required string Id { get; init; }
    public required string OfferId { get; init; }
    public required string OfferTitle { get; init; }
    public required decimal OfferPricePln { get; init; }
    public required string CounterpartyName { get; init; }
    public required string CounterpartyLocation { get; init; }
    public bool HasUnread { get; set; }
    public List<ChatMessage> Messages { get; init; } = [];
}
