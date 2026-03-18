namespace AuctionSystem.Application.DTOs;

public class BidDto
{
    public string BidderName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}