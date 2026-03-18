using AuctionSystem.Domain.Entities;

namespace AuctionSystem.Domain.Interfaces;

public interface IAuctionRepository
{
    Task<IEnumerable<Auction>> GetAllAuctionsAsync();
    Task<Auction?> GetAuctionByIdAsync(int id);
    Task UpdateAuctionAsync(Auction auction);
    Task AddBidAsync(Bid bid);
    Task SaveChangesAsync();
}