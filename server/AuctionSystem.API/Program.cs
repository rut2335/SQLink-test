using AuctionSystem.Application.Services;
using AuctionSystem.Application.DTOs; // הוספנו את זה
using AuctionSystem.Domain.Interfaces;
using AuctionSystem.Domain.Entities;
using AuctionSystem.Domain.Enums;
using AuctionSystem.Infrastructure.Data;
using AuctionSystem.Infrastructure.Repositories;
using AuctionSystem.Infrastructure.Services;
using AuctionSystem.Infrastructure.BackgroundServices;
using AuctionSystem.Infrastructure.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Services Registration (DI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=auctions.db"));

builder.Services.AddScoped<IAuctionRepository, AuctionRepository>();
builder.Services.AddScoped<IBidService, BidService>();
builder.Services.AddSingleton<IAuctionHubService, AuctionHubService>();

builder.Services.AddHostedService<AuctionClosingService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// 2. Middleware Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// 3. API Endpoints

// GET: כל המכירות (ממופה ל-DTO)
app.MapGet("/api/auctions", async (IAuctionRepository repo) => 
{
    var auctions = await repo.GetAllAuctionsAsync();
    var dtos = auctions.Select(a => new AuctionDto 
    {
        Id = a.Id,
        Title = a.Title,
        Description = a.Description,
        StartingPrice = a.StartingPrice,
        CurrentPrice = a.CurrentPrice,
        EndTime = a.EndTime,
        Status = a.Status.ToString()
    });
    return Results.Ok(dtos);
});

// GET: מכירה ספציפית עם כל ההצעות (פתרון לבעיית הלופ)
app.MapGet("/api/auctions/{id}", async (int id, IAuctionRepository repo) =>
{
    var auction = await repo.GetAuctionByIdAsync(id);
    if (auction == null) return Results.NotFound();

    var dto = new AuctionDto
    {
        Id = auction.Id,
        Title = auction.Title,
        Description = auction.Description,
        StartingPrice = auction.StartingPrice,
        CurrentPrice = auction.CurrentPrice,
        EndTime = auction.EndTime,
        Status = auction.Status.ToString(),
        Bids = auction.Bids.Select(b => new BidDto 
        { 
            BidderName = b.BidderName, 
            Amount = b.Amount, 
            CreatedAt = b.CreatedAt 
        }).OrderByDescending(b => b.Amount).ToList()
    };

    return Results.Ok(dto);
});

app.MapPost("/api/auctions/{id}/bid", async (int id, BidRequest request, IBidService bidService) =>
{
    var result = await bidService.PlaceBidAsync(id, request.BidderName, request.Amount);
    return result.Success ? Results.Ok(result) : Results.BadRequest(result.Message);
});

// 4. SignalR Hub Mapping
app.MapHub<AuctionHub>("/auctionhub");

// 5. Seed Data (נתוני דוגמה)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Auctions.Any())
    {
        context.Auctions.AddRange(
            new Auction 
            { 
                Title = "מצלמת וינטג' נדירה", 
                Description = "מצלמת פילם משנות ה-70 במצב מצוין",
                StartingPrice = 150, 
                CurrentPrice = 150, 
                EndTime = DateTime.UtcNow.AddMinutes(15), 
                Status = AuctionStatus.Active 
            },
            new Auction 
            { 
                Title = "מחשב גיימינג קצה", 
                Description = "RTX 4090, 64GB RAM - חלום של כל גיימר",
                StartingPrice = 2500, 
                CurrentPrice = 2500, 
                EndTime = DateTime.UtcNow.AddDays(1),
                Status = AuctionStatus.Active 
            }
        );
        context.SaveChanges();
    }
}

app.Run();

public record BidRequest(string BidderName, decimal Amount);