using AuctionSystem.Domain.Entities;
using AuctionSystem.Domain.Enums;
using AuctionSystem.Domain.Interfaces;

namespace AuctionSystem.Application.Services;

public class BidService : IBidService
{
    private readonly IAuctionRepository _repository;
    private readonly IAuctionHubService _hubService;

    public BidService(IAuctionRepository repository, IAuctionHubService hubService)
    {
        _repository = repository;
        _hubService = hubService;
    }

    public async Task<(bool Success, string Message)> PlaceBidAsync(int auctionId, string bidderName, decimal amount)
    {
        var auction = await _repository.GetAuctionByIdAsync(auctionId);

        if (auction == null)
        {
            return (false, "Auction not found.");
        }

        if (auction.Status != AuctionStatus.Active || DateTime.UtcNow >= auction.EndTime)
        {
            return (false, "This auction is no longer active.");
        }

        if (amount <= auction.CurrentPrice)
        {
            return (false, "Bid must be higher than the current price.");
        }

        var bid = new Bid
        {
            AuctionId = auctionId,
            BidderName = bidderName,
            Amount = amount,
            CreatedAt = DateTime.UtcNow
        };

        auction.CurrentPrice = amount;
        
        await _repository.AddBidAsync(bid);
        await _repository.UpdateAuctionAsync(auction);

        try
        {
            await _repository.SaveChangesAsync();
            
            await _hubService.NotifyNewBid(auctionId, amount);
            
            return (true, "Bid placed successfully.");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}