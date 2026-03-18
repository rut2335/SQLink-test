namespace AuctionSystem.Domain.Entities;

public class Bid
{
    public int Id { get; set; }
    
    public int AuctionId { get; set; }
    
    public string BidderName { get; set; } = string.Empty; // המשתמש שהציע [cite: 17]
    
    public decimal Amount { get; set; } 
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ניווט חזרה למכירה
    public Auction Auction { get; set; } = null!;
}