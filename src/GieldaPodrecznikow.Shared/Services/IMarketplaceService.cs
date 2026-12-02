using GieldaPodrecznikow.Shared.Models;

namespace GieldaPodrecznikow.Shared.Services;

public interface IMarketplaceService
{
    event Action? OnChanged;

    SellerInfo CurrentUser { get; }
    IReadOnlyList<string> AvailableFieldsOfStudy { get; }

    IReadOnlyList<BookOffer> GetOffers(OfferFilter? filter = null);
    IReadOnlyList<BookOffer> GetMyOffers();
    BookOffer? GetOfferById(string id);

    BookOffer AddOffer(NewOfferInput input);
    void DeleteOffer(string id);
    bool ReserveOffer(string id);

    IReadOnlyList<MessageThread> GetMessageThreads();
    int GetUnreadMessagesCount();
    MessageThread SendMessageForOffer(string offerId, string messageText);
    void SendMessageToThread(string threadId, string messageText);
    void MarkThreadAsRead(string threadId);
}
