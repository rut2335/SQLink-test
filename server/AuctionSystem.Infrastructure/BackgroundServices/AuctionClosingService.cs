using AuctionSystem.Domain.Enums;
using AuctionSystem.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AuctionSystem.Infrastructure.BackgroundServices;

public class AuctionClosingService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public AuctionClosingService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<IAuctionRepository>();
                var hubService = scope.ServiceProvider.GetRequiredService<IAuctionHubService>();

                var auctions = await repository.GetAllAuctionsAsync();
                var expiredAuctions = auctions.Where(a => a.Status == AuctionStatus.Active && a.EndTime <= DateTime.UtcNow);

                foreach (var auction in expiredAuctions)
                {
                    auction.Status = AuctionStatus.Closed;
                    await repository.UpdateAuctionAsync(auction);
                    await hubService.NotifyAuctionClosed(auction.Id);
                }

                if (expiredAuctions.Any())
                {
                    await repository.SaveChangesAsync();
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}