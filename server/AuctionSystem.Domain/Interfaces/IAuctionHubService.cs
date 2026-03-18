namespace AuctionSystem.Domain.Interfaces;

public interface IAuctionHubService
{
    Task NotifyNewBid(int auctionId, decimal newPrice);
    Task NotifyAuctionClosed(int auctionId);
}
