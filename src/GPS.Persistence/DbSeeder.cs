using GPS.Application.Abstractions.Security;
using GPS.Domain.Entities;
using GPS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence;

public sealed class DbSeeder(GpsDbContext dbContext, IPasswordHasher passwordHasher)
{
    public void Seed()
    {
        // 1. Seed user 09057942576
        SeedUser("09057942576", "User One", new[] { "DEV-09057942576-1", "DEV-09057942576-2" });

        // 2. Seed user 09216063574
        SeedUser("09216063574", "User Two", new[] { "DEV-09216063574-1", "DEV-09216063574-2" });

        dbContext.SaveChanges();

        // 3. Seed location history for DEV-09057942576-1 (User One)
        SeedLocationHistory("DEV-09057942576-1");
    }

    private void SeedUser(string mobileNumber, string fullName, string[] deviceIdentifiers)
    {
        var user = dbContext.UserAccounts
            .Include(u => u.Devices)
            .FirstOrDefault(u => u.MobileNumber == mobileNumber);

        var hashedPassword = passwordHasher.Hash("Password123!");

        if (user == null)
        {
            user = new UserAccount
            {
                Id = Guid.NewGuid(),
                FullName = fullName,
                MobileNumber = mobileNumber,
                Email = $"{mobileNumber}@example.com",
                PasswordHash = hashedPassword,
                IsActive = true
            };
            dbContext.UserAccounts.Add(user);
        }

        for (int i = 0; i < deviceIdentifiers.Length; i++)
        {
            var devId = deviceIdentifiers[i];
            if (!user.Devices.Any(d => d.DeviceIdentifier == devId))
            {
                var simNumber = $"{mobileNumber}{i + 1}";
                user.Devices.Add(new Device
                {
                    Id = Guid.NewGuid(),
                    DeviceIdentifier = devId,
                    PasswordHash = hashedPassword,
                    SimCardMobileNumber = simNumber,
                    Status = DeviceStatus.Active,
                    ActivatedAt = DateTimeOffset.UtcNow
                });
            }
        }

        // Seed subscription if not exists
        var hasSubscription = dbContext.Subscriptions.Any(s => s.UserAccountId == user.Id);
        if (!hasSubscription)
        {
            dbContext.Subscriptions.Add(new Subscription
            {
                Id = Guid.NewGuid(),
                UserAccountId = user.Id,
                Status = SubscriptionStatus.Active,
                StartsAt = DateTimeOffset.UtcNow.AddDays(-30),
                EndsAt = DateTimeOffset.UtcNow.AddYears(1),
                IsTrial = true
            });
        }
    }

    private void SeedLocationHistory(string deviceIdentifier)
    {
        var device = dbContext.Devices.FirstOrDefault(d => d.DeviceIdentifier == deviceIdentifier);
        if (device == null) return;

        // Check if we already have location points for this device to prevent duplicate seeding
        if (dbContext.LocationPoints.Any(lp => lp.DeviceId == device.Id))
        {
            return;
        }

        var locations = new List<LocationPoint>();

        // 1. Route 1: 200 points on Day 1 (2026-06-24 from 10:00:00 to 11:39:30 UTC)
        var start1 = new DateTimeOffset(2026, 6, 24, 10, 0, 0, TimeSpan.Zero);
        decimal lat1 = 35.6961m;
        decimal lng1 = 51.4068m;
        for (int i = 0; i < 200; i++)
        {
            var speed = 30 + (decimal)(15 * Math.Sin(i * 0.15));
            var heading = (decimal)((i * 12) % 360);
            lat1 += (decimal)(0.00015 * Math.Sin(i * 0.1) + 0.00008);
            lng1 += (decimal)(0.00015 * Math.Cos(i * 0.1) - 0.00004);

            locations.Add(new LocationPoint
            {
                Id = Guid.NewGuid(),
                DeviceId = device.Id,
                Latitude = lat1,
                Longitude = lng1,
                SpeedKph = Math.Round(speed, 1),
                HeadingDegrees = Math.Round(heading, 1),
                AltitudeMeters = 1200 + i * 0.5m,
                Satellites = 12,
                AccuracyMeters = 5.0m,
                RecordedAt = start1.AddSeconds(i * 30),
                ReceivedAt = start1.AddSeconds(i * 30 + 2),
                RawPayload = "seeded_history"
            });
        }

        // 2. Route 2: 100 points on Day 2 from 2:00 PM to 3:00 PM (14:00:00 to 14:49:30 UTC)
        var start2 = new DateTimeOffset(2026, 6, 25, 14, 0, 0, TimeSpan.Zero);
        decimal lat2 = 35.7291m;
        decimal lng2 = 51.3508m;
        for (int i = 0; i < 100; i++)
        {
            var speed = 45 + (decimal)(10 * Math.Cos(i * 0.2));
            var heading = (decimal)((90 + i * 8) % 360);
            lat2 += (decimal)(0.00012 * Math.Cos(i * 0.15) - 0.00006);
            lng2 += (decimal)(0.00012 * Math.Sin(i * 0.15) + 0.00009);

            locations.Add(new LocationPoint
            {
                Id = Guid.NewGuid(),
                DeviceId = device.Id,
                Latitude = lat2,
                Longitude = lng2,
                SpeedKph = Math.Round(speed, 1),
                HeadingDegrees = Math.Round(heading, 1),
                AltitudeMeters = 1150 + i * 0.3m,
                Satellites = 10,
                AccuracyMeters = 6.0m,
                RecordedAt = start2.AddSeconds(i * 30),
                ReceivedAt = start2.AddSeconds(i * 30 + 3),
                RawPayload = "seeded_history"
            });
        }

        // 3. Route 3: 100 points on Day 3 from 7:00 AM to 8:00 AM (07:00:00 to 07:49:30 UTC)
        var start3 = new DateTimeOffset(2026, 6, 26, 7, 0, 0, TimeSpan.Zero);
        decimal lat3 = 35.7012m;
        decimal lng3 = 51.4312m;
        for (int i = 0; i < 100; i++)
        {
            var speed = 25 + (decimal)(8 * Math.Sin(i * 0.1));
            var heading = (decimal)((180 + i * 15) % 360);
            lat3 += 0.00018m;
            lng3 += (decimal)(0.00006 * Math.Sin(i * 0.1));

            locations.Add(new LocationPoint
            {
                Id = Guid.NewGuid(),
                DeviceId = device.Id,
                Latitude = lat3,
                Longitude = lng3,
                SpeedKph = Math.Round(speed, 1),
                HeadingDegrees = Math.Round(heading, 1),
                AltitudeMeters = 1300 - i * 0.2m,
                Satellites = 14,
                AccuracyMeters = 4.0m,
                RecordedAt = start3.AddSeconds(i * 30),
                ReceivedAt = start3.AddSeconds(i * 30 + 1),
                RawPayload = "seeded_history"
            });
        }

        dbContext.LocationPoints.AddRange(locations);
        dbContext.SaveChanges();
    }
}
