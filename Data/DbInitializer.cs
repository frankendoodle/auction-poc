using AuctionPoc.Models;
using Microsoft.EntityFrameworkCore;

namespace AuctionPoc.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AuctionDbContext context)
    {
        if (await context.AuctionProperties.AnyAsync())
        {
            return;
        }

        var properties = new List<AuctionProperty>
        {
            new AuctionProperty
            {
                Title = "Former School",
                Street = "123 School Street",
                Address = "44,000 SF",
                City = "Oscoda",
                State = "MI",
                ZipCode = "48750",
                Country = "USA",
                StartingBid = 1,
                PropertyType = "School",
                SquareFeet = 44000,
                Description = "Excellent opportunity for affordable housing",
                BiddingCloses = DateTime.UtcNow.AddDays(5),
                ImageUrl = "/images/13167348_1.jpg",
                IsLive = true,
                HasVideo = true,
                Zoning = "Residential"
            },
            new AuctionProperty
            {
                Title = "Vacant Multi-Use Former Grocery",
                Street = "456 Main Street",
                Address = "24,500 SF Building",
                City = "Prudenville",
                State = "MI",
                ZipCode = "48651",
                Country = "USA",
                StartingBid = 150000,
                PropertyType = "Retail",
                SquareFeet = 24500,
                Acres = 2.45,
                Description = "Former grocery store with parking",
                BiddingCloses = DateTime.UtcNow.AddDays(3),
                ImageUrl = "/images/MGM1.jfif",
                IsLive = true,
                HasVideo = true,
                Zoning = "Commercial"
            },
            new AuctionProperty
            {
                Title = "Taylor Road Industrial",
                Street = "789 Taylor Road",
                Address = "L-1, Light Industrial Zoning",
                City = "Auburn Hills",
                State = "MI",
                ZipCode = "48326",
                Country = "USA",
                StartingBid = 25000,
                PropertyType = "Industrial",
                SquareFeet = 0,
                Acres = 19.84,
                Description = "19.84 Acres",
                BiddingCloses = DateTime.UtcNow.AddDays(7),
                ImageUrl = "/images/03d989b5.jpg",
                IsLive = true,
                HasVideo = false,
                Zoning = "L-1, Light Industrial"
            },
            new AuctionProperty
            {
                Title = "The Vegas Motel",
                Street = "2315 N Broadway",
                Address = "170 Rooms",
                City = "Minot",
                State = "ND",
                ZipCode = "58703",
                Country = "USA",
                StartingBid = 600000,
                PropertyType = "Hotel",
                SquareFeet = 335385,
                Description = "335,385 SF Building • 15,000+ VPD • 2315 N Broadway",
                BiddingCloses = DateTime.UtcNow.AddDays(4),
                ImageUrl = "/images/Capture.JPG",
                IsLive = true,
                HasVideo = true,
                Zoning = "Commercial"
            },
            new AuctionProperty
            {
                Title = "5.3 Acres of Commercially Zoned Freeway Frontage",
                Street = "1100 I-20",
                Address = "5.3 Acres",
                City = "Grand Prairie",
                State = "TX",
                ZipCode = "75062",
                Country = "USA",
                StartingBid = 750000,
                PropertyType = "Land",
                Acres = 5.3,
                Description = "1100 I-20",
                BiddingCloses = DateTime.UtcNow.AddDays(2),
                ImageUrl = "/images/Capture2.JPG",
                IsLive = true,
                HasVideo = true,
                IsOpportunityZone = true,
                Zoning = "Commercial"
            },
            new AuctionProperty
            {
                Title = "Former Markham Animal Clinic",
                Street = "3441-3451 W 159th St",
                Address = "3441-3451 W 159th St",
                City = "Markham",
                State = "IL",
                ZipCode = "60428",
                Country = "USA",
                StartingBid = 50000,
                PropertyType = "Medical",
                SquareFeet = 0,
                Description = "High visibility in a desirable area",
                BiddingCloses = DateTime.UtcNow.AddDays(6),
                ImageUrl = "/images/1.JPG",
                IsLive = true,
                HasVideo = true,
                IsOpportunityZone = true,
                Zoning = "Commercial"
            },
            new AuctionProperty
            {
                Title = "73 +/- Acres | Crowley, TX",
                Street = "N Trail St",
                Address = "Over 220 Lots",
                City = "Crowley",
                State = "TX",
                ZipCode = "76036",
                Country = "USA",
                StartingBid = 500000,
                PropertyType = "Land",
                Acres = 73,
                Description = "N Trail St",
                BiddingCloses = DateTime.UtcNow.AddDays(8),
                ImageUrl = "/images/2.JPG",
                IsLive = true,
                HasVideo = false,
                Zoning = "Residential"
            },
            new AuctionProperty
            {
                Title = "113 Carnegie St",
                Street = "113 Carnegie St",
                Address = "13.2 Acres",
                City = "Greenwood",
                State = "MS",
                ZipCode = "38930",
                Country = "USA",
                StartingBid = 300000,
                PropertyType = "Industrial",
                Acres = 13.2,
                Description = "3 Parcels",
                BiddingCloses = DateTime.UtcNow.AddDays(5),
                ImageUrl = "/images/T2JPG.JPG",
                IsLive = true,
                HasVideo = true,
                Zoning = "Industrial"
            }
        };

        await context.AuctionProperties.AddRangeAsync(properties);
        await context.SaveChangesAsync();
    }
}
