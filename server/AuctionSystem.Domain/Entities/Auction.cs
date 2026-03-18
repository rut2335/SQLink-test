using AuctionSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AuctionSystem.Domain.Entities;

public class Auction
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal StartingPrice { get; set; }
    
    public decimal CurrentPrice { get; set; } 

    public DateTime EndTime { get; set; }
    
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;

    public List<Bid> Bids { get; set; } = new();

    [Timestamp]
    public byte[]? RowVersion { get; set; } 
}