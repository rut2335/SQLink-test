namespace AuctionSystem.Domain.Interfaces;

public interface IBidService
{
    Task<(bool Success, string Message)> PlaceBidAsync(int auctionId, string bidderName, decimal amount);
}