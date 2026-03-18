using AuctionSystem.Domain.Entities;
using AuctionSystem.Domain.Interfaces;
using AuctionSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Infrastructure.Repositories;

public class AuctionRepository : IAuctionRepository
{
    private readonly AppDbContext _context;

    public AuctionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Auction>> GetAllAuctionsAsync()
    {
        return await _context.Auctions.ToListAsync();
    }

    public async Task<Auction?> GetAuctionByIdAsync(int id)
    {
        return await _context.Auctions
            .Include(a => a.Bids)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task UpdateAuctionAsync(Auction auction)
    {
        _context.Auctions.Update(auction);
        await Task.CompletedTask; // EF עוקב אחרי השינויים, השמירה תתבצע ב-SaveChangesAsync
    }

    public async Task AddBidAsync(Bid bid)
    {
        await _context.Bids.AddAsync(bid);
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // כאן נטפל במצב שבו שני אנשים הגישו הצעה בו זמנית
            throw new Exception("מישהו אחר כבר עדכן את המכירה הזו. נסה שוב.");
        }
    }
}