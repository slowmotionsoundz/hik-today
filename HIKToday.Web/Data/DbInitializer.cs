using HIKToday.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Data;

/// <summary>
/// Migrates the database and seeds default roles, HIK teams, pitches, and sample events.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        await EnsureRolesAsync(roleManager);
        await EnsureScheduleDataAsync(context);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roleNames = ["Admin", "Coach", "Parent"];
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    private static async Task EnsureScheduleDataAsync(ApplicationDbContext context)
    {
        if (!await context.Teams.AnyAsync())
        {
            context.Teams.Add(new Team
            {
                Name = "HIK U12 Boys",
                AgeGroup = "U12",
                XpsSourceName = "HIK U12 Drenge"
            });
            await context.SaveChangesAsync();
        }

        if (!await context.Pitches.AnyAsync())
        {
            context.Pitches.AddRange(
                new Pitch
                {
                    Name = "Maglegårdsvej Kunst 1",
                    Address = "Maglegårdsvej 12, 2900 Hellerup",
                    SurfaceType = "Artificial turf",
                    IsOutdoor = true
                },
                new Pitch
                {
                    Name = "Maglegårdsvej Kunst 2",
                    Address = "Maglegårdsvej 12, 2900 Hellerup",
                    SurfaceType = "Artificial turf",
                    IsOutdoor = true
                },
                new Pitch
                {
                    Name = "Gentofte Sportspark",
                    Address = "Ved Stadion 14, 2820 Gentofte",
                    SurfaceType = "Grass",
                    IsOutdoor = true
                });
            await context.SaveChangesAsync();
        }

        if (!await context.Events.AnyAsync())
        {
            var team = await context.Teams.FirstAsync();
            var kunst2 = await context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 2");
            var gentofte = await context.Pitches.FirstAsync(p => p.Name == "Gentofte Sportspark");

            var today = DateTime.Today;
            var daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
            if (daysUntilSaturday == 0)
            {
                daysUntilSaturday = 7;
            }
            var nextSaturday = today.AddDays(daysUntilSaturday);

            var training = new ClubEvent
            {
                TeamId = team.Id,
                PitchId = kunst2.Id,
                Title = "Training",
                EventType = "Training",
                StartTime = today.AddHours(17),
                EndTime = today.AddHours(18).AddMinutes(30),
                Status = "Changed",
                XpsOriginalNote = "was Kunst 1",
                CoachNote = "Kunst 1 is frozen today. Meet at Kunst 2 at 16:50."
            };

            var match = new ClubEvent
            {
                TeamId = team.Id,
                PitchId = gentofte.Id,
                Title = "Match vs. B.93",
                EventType = "Match",
                StartTime = nextSaturday.AddHours(10),
                EndTime = nextSaturday.AddHours(11).AddMinutes(30),
                Status = "Confirmed"
            };

            context.Events.AddRange(training, match);
            await context.SaveChangesAsync();

            var attendances = new List<Attendance>();
            for (var i = 1; i <= 14; i++)
            {
                attendances.Add(new Attendance
                {
                    ClubEventId = training.Id,
                    UserId = $"seed-u12-{i}",
                    PlayerName = $"Player {i}",
                    Response = "Going"
                });
            }

            for (var i = 1; i <= 11; i++)
            {
                attendances.Add(new Attendance
                {
                    ClubEventId = match.Id,
                    UserId = $"seed-u12-{i}",
                    PlayerName = $"Player {i}",
                    Response = "Going"
                });
            }

            context.Attendances.AddRange(attendances);
            await context.SaveChangesAsync();
        }
    }
}
