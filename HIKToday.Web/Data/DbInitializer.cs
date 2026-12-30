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
            context.Teams.AddRange(
                new Team
                {
                    Name = "HIK U14 T1",
                    AgeGroup = "U14",
                    XpsSourceName = "HIK U14 Drenge T1"
                },
                new Team
                {
                    Name = "HIK U14 T2",
                    AgeGroup = "U14",
                    XpsSourceName = "HIK U14 Drenge T2"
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

        if (!await context.Pitches.AnyAsync(p => p.Name == "Offsite / Non-football"))
        {
            context.Pitches.Add(new Pitch
            {
                Name = "Offsite / Non-football",
                Address = "See event location",
                SurfaceType = "Offsite",
                IsOutdoor = false
            });
            await context.SaveChangesAsync();
        }

        var runCoachDemo = string.Equals(
            Environment.GetEnvironmentVariable("HIK_SEED_COACH_DEMO"),
            "1",
            StringComparison.Ordinal);

        if (runCoachDemo)
        {
            var personalEvents = await context.Events
                .Where(e => e.Title.Contains("Birthday") || e.Title.Contains("Zonterapi"))
                .ToListAsync();
            if (personalEvents.Count > 0)
            {
                context.Events.RemoveRange(personalEvents);
                await context.SaveChangesAsync();
            }
        }

        if (!await context.Events.AnyAsync() || (runCoachDemo && !await context.Events.AnyAsync(e => e.EventType == "Match" && e.StartTime >= DateTime.Today)))
        {
            var t1 = await context.Teams.FirstAsync(t => t.Name.Contains("T1")) ?? await context.Teams.FirstAsync();
            var t2 = await context.Teams.FirstOrDefaultAsync(t => t.Name.Contains("T2")) ?? t1;
            var kunst1 = await context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 1");
            var kunst2 = await context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 2");
            var gentofte = await context.Pitches.FirstAsync(p => p.Name == "Gentofte Sportspark");

            var today = DateTime.Today;
            var daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
            if (daysUntilSaturday == 0)
            {
                daysUntilSaturday = 7;
            }
            var nextSaturday = today.AddDays(daysUntilSaturday);

            var t1Training = new ClubEvent
            {
                TeamId = t1.Id,
                PitchId = kunst2.Id,
                Title = "Training",
                EventType = "Training",
                StartTime = today.AddHours(17),
                EndTime = today.AddHours(18).AddMinutes(30),
                Status = "Changed",
                XpsOriginalNote = "was Kunst 1",
                CoachNote = "Kunst 1 is frozen today. Meet at Kunst 2 at 16:50."
            };

            var t1Match = new ClubEvent
            {
                TeamId = t1.Id,
                PitchId = gentofte.Id,
                Title = "Match vs. B.93",
                EventType = "Match",
                StartTime = nextSaturday.AddHours(10),
                EndTime = nextSaturday.AddHours(11).AddMinutes(30),
                Status = "Confirmed"
            };

            var t2Training = new ClubEvent
            {
                TeamId = t2.Id,
                PitchId = kunst1.Id,
                Title = "T2 Training",
                EventType = "Training",
                StartTime = today.AddDays(2).AddHours(17).AddMinutes(30),
                EndTime = today.AddDays(2).AddHours(19),
                Status = "Confirmed"
            };

            context.Events.AddRange(t1Training, t1Match, t2Training);
            await context.SaveChangesAsync();

            string[] playerNames =
            [
                "Oliver Hansen", "Lucas Møller", "Noah Lind", "William Holm",
                "Oscar Nørgaard", "Emil Madsen", "Victor Jensen", "Alfred Krog",
                "Carl Sørensen", "Malthe Bruun", "Valdemar Lund", "August Bech",
                "Elias Friis", "Theo Vestergaard"
            ];

            var attendances = new List<Attendance>();
            for (var i = 0; i < playerNames.Length; i++)
            {
                attendances.Add(new Attendance
                {
                    ClubEventId = t1Training.Id,
                    VisitorId = $"seed-u14-t1-{i + 1}",
                    PlayerName = playerNames[i],
                    Response = "Going"
                });
            }

            attendances.Add(new Attendance
            {
                ClubEventId = t1Training.Id,
                VisitorId = "seed-u14-t1-15",
                PlayerName = "Mikkel Krogh",
                Response = "NotGoing"
            });

            for (var i = 0; i < 11; i++)
            {
                attendances.Add(new Attendance
                {
                    ClubEventId = t1Match.Id,
                    VisitorId = $"seed-u14-t1-{i + 1}",
                    PlayerName = playerNames[i],
                    Response = "Going"
                });
            }

            for (var i = 0; i < 9; i++)
            {
                attendances.Add(new Attendance
                {
                    ClubEventId = t2Training.Id,
                    VisitorId = $"seed-u14-t2-{i + 1}",
                    PlayerName = $"T2 Player {i + 1}",
                    Response = "Going"
                });
            }

            context.Attendances.AddRange(attendances);
            await context.SaveChangesAsync();
        }
    }
}
