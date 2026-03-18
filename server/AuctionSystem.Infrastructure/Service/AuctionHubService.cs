using AuctionSystem.Domain.Interfaces;
using AuctionSystem.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AuctionSystem.Infrastructure.Services;

public class AuctionHubService : IAuctionHubService
{
    private readonly IHubContext<AuctionHub> _hubContext;

    public AuctionHubService(IHubContext<AuctionHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyNewBid(int auctionId, decimal newPrice)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveNewBid", auctionId, newPrice);
    }

    public async Task NotifyAuctionClosed(int auctionId)
    {
        await _hubContext.Clients.All.SendAsync("AuctionClosed", auctionId);
    }
}