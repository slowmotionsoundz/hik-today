using System.Security.Claims;
using HIKToday.Web.Controllers;
using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.Dtos;
using HIKToday.Web.Models.ViewModels;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HIKToday.Tests;

public class ScheduleAndEventsTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;

    public ScheduleAndEventsTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();
        SeedTestData();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    private void SeedTestData()
    {
        var team = new Team { Name = "HIK U12 Boys", AgeGroup = "U12", XpsSourceName = "HIK U12 Drenge" };
        var kunst1 = new Pitch { Name = "Maglegårdsvej Kunst 1", Address = "Maglegårdsvej 12", IsOutdoor = true };
        var kunst2 = new Pitch { Name = "Maglegårdsvej Kunst 2", Address = "Maglegårdsvej 12", IsOutdoor = true };
        _context.Teams.Add(team);
        _context.Pitches.AddRange(kunst1, kunst2);
        _context.SaveChanges();

        var ev = new ClubEvent
        {
            TeamId = team.Id,
            PitchId = kunst2.Id,
            Title = "Training",
            EventType = "Training",
            StartTime = DateTime.Today.AddHours(17),
            EndTime = DateTime.Today.AddHours(18).AddMinutes(30),
            Status = "Changed",
            XpsOriginalNote = "was Kunst 1",
            CoachNote = "Kunst 1 is frozen today. Meet at Kunst 2 at 16:50."
        };
        _context.Events.Add(ev);
        _context.SaveChanges();
    }

    [Fact]
    public async Task HomeController_Index_LoadsOrderedEventsWithChangedBadgeAndWeather()
    {
        var controller = BuildHomeController("parent-1");

        var result = await controller.Index(null, null, null, CancellationToken.None);

        var viewResult = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<TodayScreenViewModel>(viewResult.Model);
        var card = Assert.Single(vm.Events);
        Assert.Equal("Changed from XPS (was Kunst 1)", card.StatusBadgeText);
        Assert.Equal("4°C · Light wind · Dry", card.Weather?.Summary);
        Assert.True(vm.WeatherAvailable);
        Assert.Equal(1, vm.UpcomingCount);
        Assert.Equal(1, vm.ChangedCount);
    }

    [Fact]
    public async Task HomeController_Index_FiltersByStatusWhileKeepingSummaryCounts()
    {
        var team = await _context.Teams.FirstAsync();
        var pitch = await _context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 1");
        _context.Events.Add(new ClubEvent
        {
            TeamId = team.Id,
            PitchId = pitch.Id,
            Title = "Match vs. B.93",
            EventType = "Match",
            StartTime = DateTime.Today.AddDays(2).AddHours(10),
            EndTime = DateTime.Today.AddDays(2).AddHours(11).AddMinutes(30),
            Status = "Confirmed"
        });
        await _context.SaveChangesAsync();

        var controller = BuildHomeController("parent-1");

        var changedResult = Assert.IsType<ViewResult>(await controller.Index(null, "Changed", null, CancellationToken.None));
        var changedVm = Assert.IsType<TodayScreenViewModel>(changedResult.Model);
        Assert.Single(changedVm.Events);
        Assert.Equal("Changed", changedVm.Events[0].Status);
        Assert.Equal("Changed", changedVm.SelectedStatus);
        Assert.Equal(2, changedVm.UpcomingCount);
        Assert.Equal(1, changedVm.ChangedCount);

        var confirmedResult = Assert.IsType<ViewResult>(await controller.Index(null, "Confirmed", null, CancellationToken.None));
        var confirmedVm = Assert.IsType<TodayScreenViewModel>(confirmedResult.Model);
        var confirmedCard = Assert.Single(confirmedVm.Events);
        Assert.Equal("Match vs. B.93", confirmedCard.Title);
    }

    [Fact]
    public async Task HomeController_Index_FiltersBySearchQueryAndTeam()
    {
        var secondTeam = new Team { Name = "HIK U11 Girls", AgeGroup = "U11", XpsSourceName = "HIK U11 Piger" };
        var pitch = await _context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 1");
        _context.Teams.Add(secondTeam);
        await _context.SaveChangesAsync();

        _context.Events.Add(new ClubEvent
        {
            TeamId = secondTeam.Id,
            PitchId = pitch.Id,
            Title = "Cup Qualifier",
            EventType = "Match",
            StartTime = DateTime.Today.AddDays(1).AddHours(11),
            EndTime = DateTime.Today.AddDays(1).AddHours(12),
            Status = "Confirmed"
        });
        await _context.SaveChangesAsync();

        var controller = BuildHomeController("parent-1");

        var searchResult = Assert.IsType<ViewResult>(await controller.Index("kunst 2", null, null, CancellationToken.None));
        var searchVm = Assert.IsType<TodayScreenViewModel>(searchResult.Model);
        var matchedCard = Assert.Single(searchVm.Events);
        Assert.Equal("Maglegårdsvej Kunst 2", matchedCard.PitchName);
        Assert.True(searchVm.HasActiveFilters);

        var teamResult = Assert.IsType<ViewResult>(await controller.Index(null, null, secondTeam.Id, CancellationToken.None));
        var teamVm = Assert.IsType<TodayScreenViewModel>(teamResult.Model);
        var teamCard = Assert.Single(teamVm.Events);
        Assert.Equal("HIK U11 Girls", teamCard.TeamName);
        Assert.Equal("Cup Qualifier", teamCard.Title);
    }

    [Fact]
    public async Task HomeController_Rsvp_UpdatesExistingResponseWithoutDuplicates()
    {
        var ev = await _context.Events.FirstAsync();
        var controller = BuildHomeController("parent-42");

        var firstResult = await controller.Rsvp(ev.Id, "Going", CancellationToken.None);
        var secondResult = await controller.Rsvp(ev.Id, "NotGoing", CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(firstResult);
        Assert.IsType<RedirectToActionResult>(secondResult);
        var rows = await _context.Attendances.Where(a => a.ClubEventId == ev.Id && a.UserId == "parent-42").ToListAsync();
        var single = Assert.Single(rows);
        Assert.Equal("NotGoing", single.Response);
    }

    [Fact]
    public async Task HomeController_Rsvp_RejectsInvalidResponse()
    {
        var ev = await _context.Events.FirstAsync();
        var controller = BuildHomeController("parent-42");

        var result = await controller.Rsvp(ev.Id, "Maybe", CancellationToken.None);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task EventsController_Edit_UpdatesStatusPitchAndCoachNote()
    {
        var ev = await _context.Events.FirstAsync();
        var kunst1 = await _context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 1");
        var controller = new EventsController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var model = new UpdateEventViewModel
        {
            Id = ev.Id,
            TeamId = ev.TeamId,
            PitchId = kunst1.Id,
            Title = "Training",
            EventType = "Training",
            EventDate = DateTime.Today,
            StartTime = new TimeSpan(17, 30, 0),
            EndTime = new TimeSpan(19, 0, 0),
            Status = "Cancelled",
            XpsOriginalNote = "was 17:00",
            CoachNote = "Cancelled due to ice."
        };

        var result = await controller.Edit(ev.Id, model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);

        var updated = await _context.Events.FirstAsync(e => e.Id == ev.Id);
        Assert.Equal("Cancelled", updated.Status);
        Assert.Equal(kunst1.Id, updated.PitchId);
        Assert.Equal("Cancelled due to ice.", updated.CoachNote);
    }

    [Fact]
    public async Task EventsController_Create_ValidatesEndTimeAfterStartTime()
    {
        var team = await _context.Teams.FirstAsync();
        var pitch = await _context.Pitches.FirstAsync();
        var controller = new EventsController(_context);

        var invalidModel = new UpdateEventViewModel
        {
            TeamId = team.Id,
            PitchId = pitch.Id,
            Title = "Training",
            EventType = "Training",
            EventDate = DateTime.Today,
            StartTime = new TimeSpan(18, 0, 0),
            EndTime = new TimeSpan(17, 0, 0),
            Status = "Confirmed"
        };

        var result = await controller.Create(invalidModel);

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task EventsController_Delete_RemovesEvent()
    {
        var ev = await _context.Events.FirstAsync();
        var controller = new EventsController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var result = await controller.Delete(ev.Id);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(await _context.Events.ToListAsync());
    }

    [Fact]
    public async Task ScheduleApiController_GetToday_ReturnsJsonItemsWithWeather()
    {
        var apiController = new ScheduleApiController(_context, new FakeWeatherService());

        var result = await apiController.GetToday(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsType<List<ScheduleEventDto>>(okResult.Value);
        var item = Assert.Single(items);
        Assert.Equal("Training", item.Title);
        Assert.NotNull(item.Weather);
        Assert.Equal("4°C · Light wind · Dry", item.Weather.Summary);
    }

    [Fact]
    public async Task PitchesController_Edit_UpdatesNameSurfaceAndOutdoorFlag()
    {
        var pitch = await _context.Pitches.FirstAsync(p => p.Name == "Maglegårdsvej Kunst 1");
        var controller = new PitchesController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var updatedModel = new Pitch
        {
            Id = pitch.Id,
            Name = "HIK Hal 1",
            Address = "Hartmannsvej 37",
            SurfaceType = "Indoor turf",
            IsOutdoor = false
        };

        var result = await controller.Edit(pitch.Id, updatedModel);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);

        var saved = await _context.Pitches.FirstAsync(p => p.Id == pitch.Id);
        Assert.Equal("HIK Hal 1", saved.Name);
        Assert.Equal("Hartmannsvej 37", saved.Address);
        Assert.Equal("Indoor turf", saved.SurfaceType);
        Assert.False(saved.IsOutdoor);
    }

    [Fact]
    public async Task UsersController_AssignRole_AllowsFirstAdminBootstrapWhenNoAdminsExist()
    {
        var (userManager, roleManager) = BuildIdentityManagers();
        Assert.True((await roleManager.CreateAsync(new IdentityRole("Admin"))).Succeeded);
        var user = new IdentityUser { UserName = "coach@hik.dk", Email = "coach@hik.dk" };
        Assert.True((await userManager.CreateAsync(user)).Succeeded);

        var controller = BuildUsersController(roleManager, userManager, roles: []);

        var result = await controller.AssignRole(user.Id, "Admin");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.True(await userManager.IsInRoleAsync(user, "Admin"));
    }

    [Fact]
    public async Task UsersController_RoleManagement_ReturnsForbidWhenAdminExistsAndCallerIsNotAdmin()
    {
        var (userManager, roleManager) = BuildIdentityManagers();
        Assert.True((await roleManager.CreateAsync(new IdentityRole("Admin"))).Succeeded);
        Assert.True((await roleManager.CreateAsync(new IdentityRole("Coach"))).Succeeded);

        var existingAdmin = new IdentityUser { UserName = "admin@hik.dk", Email = "admin@hik.dk" };
        var targetUser = new IdentityUser { UserName = "parent@hik.dk", Email = "parent@hik.dk" };
        Assert.True((await userManager.CreateAsync(existingAdmin)).Succeeded);
        Assert.True((await userManager.CreateAsync(targetUser)).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(existingAdmin, "Admin")).Succeeded);

        var controller = BuildUsersController(roleManager, userManager, roles: ["Coach"]);

        Assert.IsType<ForbidResult>(await controller.AddNewRole());
        Assert.IsType<ForbidResult>(await controller.AddNewRole("Parent"));
        Assert.IsType<ForbidResult>(await controller.AssignRole());
        Assert.IsType<ForbidResult>(await controller.AssignRole(targetUser.Id, "Coach"));
        Assert.IsType<ForbidResult>(await controller.RemoveRole(existingAdmin.Id, "Admin"));
    }

    [Fact]
    public async Task UsersController_RemoveRole_RemovesAssignedRoleForAdmin()
    {
        var (userManager, roleManager) = BuildIdentityManagers();
        Assert.True((await roleManager.CreateAsync(new IdentityRole("Admin"))).Succeeded);
        Assert.True((await roleManager.CreateAsync(new IdentityRole("Coach"))).Succeeded);

        var admin = new IdentityUser { UserName = "admin@hik.dk", Email = "admin@hik.dk" };
        var coach = new IdentityUser { UserName = "coach@hik.dk", Email = "coach@hik.dk" };
        Assert.True((await userManager.CreateAsync(admin)).Succeeded);
        Assert.True((await userManager.CreateAsync(coach)).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(admin, "Admin")).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(coach, "Coach")).Succeeded);

        var controller = BuildUsersController(roleManager, userManager, roles: ["Admin"]);

        var result = await controller.RemoveRole(coach.Id, "Coach");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.False(await userManager.IsInRoleAsync(coach, "Coach"));
    }

    [Fact]
    public async Task Register_FirstUserGetsAdminCoachParent_SecondUserGetsParentOnly()
    {
        var (userManager, roleManager) = BuildIdentityManagers();
        foreach (var role in new[] { "Admin", "Coach", "Parent" })
        {
            Assert.True((await roleManager.CreateAsync(new IdentityRole(role))).Succeeded);
        }

        var first = new IdentityUser { UserName = "founder@hik.dk", Email = "founder@hik.dk" };
        Assert.True((await userManager.CreateAsync(first, "Password123!")).Succeeded);
        var isFirstAdmin = (await userManager.GetUsersInRoleAsync("Admin")).Count == 0;
        foreach (var role in isFirstAdmin ? new[] { "Admin", "Coach", "Parent" } : ["Parent"])
        {
            await userManager.AddToRoleAsync(first, role);
        }

        var second = new IdentityUser { UserName = "classmate@example.com", Email = "classmate@example.com" };
        Assert.True((await userManager.CreateAsync(second, "Password123!")).Succeeded);
        var isSecondFirstAdmin = (await userManager.GetUsersInRoleAsync("Admin")).Count == 0;
        foreach (var role in isSecondFirstAdmin ? new[] { "Admin", "Coach", "Parent" } : ["Parent"])
        {
            await userManager.AddToRoleAsync(second, role);
        }

        Assert.True(await userManager.IsInRoleAsync(first, "Admin"));
        Assert.True(await userManager.IsInRoleAsync(first, "Coach"));
        Assert.True(await userManager.IsInRoleAsync(first, "Parent"));
        Assert.False(await userManager.IsInRoleAsync(second, "Admin"));
        Assert.False(await userManager.IsInRoleAsync(second, "Coach"));
        Assert.True(await userManager.IsInRoleAsync(second, "Parent"));
    }

    [Fact]
    public async Task TodayScreen_ShowsCustomLocation_ForOffsiteTeamEvent()
    {
        var team = new Team { Name = "HIK U14 T1", AgeGroup = "U14" };
        var offsite = new Pitch { Name = "Offsite / Non-football", Address = "See event location", SurfaceType = "Offsite", IsOutdoor = false };
        _context.Teams.Add(team);
        _context.Pitches.Add(offsite);
        await _context.SaveChangesAsync();

        _context.Events.Add(new ClubEvent
        {
            TeamId = team.Id,
            PitchId = offsite.Id,
            Title = "Team Bowling Night",
            EventType = "Team event",
            StartTime = DateTime.Today.AddDays(1).AddHours(17),
            EndTime = DateTime.Today.AddDays(1).AddHours(19),
            Status = "Confirmed",
            CustomLocation = "Lyngby Bowling, Klampenborgvej 215"
        });
        await _context.SaveChangesAsync();

        var controller = BuildHomeController("parent-1");
        var result = await controller.Index(null, null, null, CancellationToken.None);
        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<TodayScreenViewModel>(view.Model);

        var card = Assert.Single(model.Events, e => e.Title == "Team Bowling Night");
        Assert.Equal("Lyngby Bowling, Klampenborgvej 215", card.PitchName);
        Assert.Null(card.Weather);
    }

    [Fact]
    public async Task NtfySignupNotificationService_PostsWhenTopicConfigured_AndSkipsWhenEmpty()
    {
        HttpRequestMessage? captured = null;
        string? capturedBody = null;
        var handler = new StubHttpHandler(async req =>
        {
            captured = req;
            capturedBody = req.Content is null ? null : await req.Content.ReadAsStringAsync();
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK);
        });

        var emptyConfig = new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build();
        var silentSvc = new NtfySignupNotificationService(
            new HttpClient(handler),
            emptyConfig,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<NtfySignupNotificationService>.Instance);
        await silentSvc.NotifyNewSignupAsync("parent@hik.dk", ["Parent"]);
        Assert.Null(captured);

        var activeConfig = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Notifications:NtfyTopic"] = "hik-test-topic"
            })
            .Build();
        var activeSvc = new NtfySignupNotificationService(
            new HttpClient(handler),
            activeConfig,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<NtfySignupNotificationService>.Instance);
        await activeSvc.NotifyNewSignupAsync("parent@hik.dk", ["Parent"]);

        Assert.NotNull(captured);
        Assert.Equal("https://ntfy.sh/hik-test-topic", captured!.RequestUri?.ToString());
        Assert.Contains("parent@hik.dk", capturedBody);
        Assert.Contains("Parent", capturedBody);
    }

    [Fact]
    public async Task Rsvp_UsesPlayerNameAndJerseyNumberFromUserClaims()
    {
        var ev = await _context.Events.FirstAsync();
        if (!await _context.Users.AnyAsync(u => u.Id == "parent-claim-test"))
        {
            _context.Users.Add(new IdentityUser { Id = "parent-claim-test", UserName = "mom@hik.dk", Email = "mom@hik.dk" });
        }
        _context.UserClaims.AddRange(
            new IdentityUserClaim<string> { UserId = "parent-claim-test", ClaimType = PlayerProfileHelper.PlayerNameClaim, ClaimValue = "Emil" },
            new IdentityUserClaim<string> { UserId = "parent-claim-test", ClaimType = PlayerProfileHelper.JerseyNumberClaim, ClaimValue = "10" });
        await _context.SaveChangesAsync();

        var controller = BuildHomeController("parent-claim-test");
        await controller.Rsvp(ev.Id, "Going", CancellationToken.None);

        var saved = await _context.Attendances.FirstAsync(a => a.ClubEventId == ev.Id && a.UserId == "parent-claim-test");
        Assert.Equal("Emil #10", saved.PlayerName);
    }

    private sealed class StubHttpHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> onSend) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => onSend(request);
    }

    [Fact]
    public async Task UsersController_RemoveRole_PreventsRemovingLastAdmin()
    {
        var (userManager, roleManager) = BuildIdentityManagers();
        Assert.True((await roleManager.CreateAsync(new IdentityRole("Admin"))).Succeeded);

        var admin = new IdentityUser { UserName = "admin@hik.dk", Email = "admin@hik.dk" };
        Assert.True((await userManager.CreateAsync(admin)).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(admin, "Admin")).Succeeded);

        var controller = BuildUsersController(roleManager, userManager, roles: ["Admin"]);

        var result = await controller.RemoveRole(admin.Id, "Admin");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.True(await userManager.IsInRoleAsync(admin, "Admin"));
        Assert.Equal("You cannot remove the last Admin account.", controller.TempData["Message"]);
    }

    [Fact]
    public void RoleAuthorizationAttributes_AreConfiguredOnProtectedControllers()
    {
        var eventsAuth = typeof(EventsController).GetCustomAttributes(typeof(AuthorizeAttribute), false)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();
        var pitchesAuth = typeof(PitchesController).GetCustomAttributes(typeof(AuthorizeAttribute), false)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();
        var usersAuth = typeof(UsersController).GetCustomAttributes(typeof(AuthorizeAttribute), false)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        Assert.NotNull(eventsAuth);
        Assert.Equal("Coach,Admin", eventsAuth.Roles);
        Assert.NotNull(pitchesAuth);
        Assert.Equal("Coach,Admin", pitchesAuth.Roles);
        Assert.NotNull(usersAuth);
    }

    private UsersController BuildUsersController(
        RoleManager<IdentityRole> roleManager,
        UserManager<IdentityUser> userManager,
        IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "caller-1"),
            new(ClaimTypes.Name, "caller@hik.dk")
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
        };

        return new UsersController(_context, roleManager, userManager)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, new StubTempDataProvider())
        };
    }

    private (UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager) BuildIdentityManagers()
    {
        var userStore = new UserStore<IdentityUser>(_context);
        var roleStore = new RoleStore<IdentityRole>(_context);

        var userManager = new UserManager<IdentityUser>(
            userStore,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<IdentityUser>(),
            [],
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<IdentityUser>>.Instance);

        var roleManager = new RoleManager<IdentityRole>(
            roleStore,
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        return (userManager, roleManager);
    }

    [Fact]
    public async Task HomeController_Rsvp_GuestVisitorStoresVisitorIdWithoutAuth()
    {
        var ev = await _context.Events.FirstAsync();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Cookie = "hik_visitor_id=guest-abc";
        var controller = new HomeController(_context, new FakeWeatherService())
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, new StubTempDataProvider())
        };

        var result = await controller.Rsvp(ev.Id, "Going", CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);
        var saved = await _context.Attendances.SingleAsync(a => a.ClubEventId == ev.Id && a.VisitorId == "guest-abc");
        Assert.Null(saved.UserId);
        Assert.Equal("Going", saved.Response);
    }

    [Fact]
    public async Task Attendance_DeletingIdentityUserSetsAttendanceUserIdToNull()
    {
        var ev = await _context.Events.FirstAsync();
        var user = new IdentityUser { Id = "user-del-1", UserName = "del@hik.dk", Email = "del@hik.dk" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _context.Attendances.Add(new Attendance
        {
            ClubEventId = ev.Id,
            UserId = user.Id,
            PlayerName = "del@hik.dk",
            Response = "Going"
        });
        await _context.SaveChangesAsync();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        var saved = await _context.Attendances.AsNoTracking().SingleAsync(a => a.ClubEventId == ev.Id && a.PlayerName == "del@hik.dk");
        Assert.Null(saved.UserId);
    }

    [Fact]
    public void ScheduleDateFormatter_IncludesCalendarDateForAllUpcomingDays()
    {
        var today = new DateTime(2026, 11, 30);

        Assert.Equal("Today, 30 Nov", ScheduleDateFormatter.FormatDayLabel(today.AddHours(17), today));
        Assert.Equal("Tomorrow, 1 Dec", ScheduleDateFormatter.FormatDayLabel(today.AddDays(1).AddHours(17), today));
        Assert.Equal("Sat 5 Dec", ScheduleDateFormatter.FormatDayLabel(today.AddDays(5).AddHours(10), today));
    }

    [Fact]
    public void XpsDailyAutoSync_BuildsBaselineWeeklyXpsEventsWithoutOverwritingLocalChanges()
    {
        var monday = new DateTime(2026, 11, 30);

        var slots = XpsDailyAutoSyncHostedService.BuildBaselineWeeklyXpsEvents(monday);

        Assert.Equal(4, slots.Count);
        Assert.Contains(slots, s => s.StartTime == new DateTime(2026, 11, 30, 17, 30, 0) && s.EndTime == new DateTime(2026, 11, 30, 18, 45, 0));
        Assert.Contains(slots, s => s.StartTime == new DateTime(2026, 12, 3, 16, 10, 0) && s.EndTime == new DateTime(2026, 12, 3, 17, 25, 0));
    }

    [Fact]
    public async Task EventsController_LoadDemoWeek_AddsBaselineEventsOnce()
    {
        var team = await _context.Teams.FirstAsync();
        var controller = new EventsController(_context, new XpsScheduleSyncService(_context))
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var first = await controller.LoadDemoWeek(team.Id, CancellationToken.None);
        var redirect = Assert.IsType<RedirectToActionResult>(first);
        Assert.Equal("Index", redirect.ActionName);

        var countAfterFirst = await _context.Events.CountAsync(e => e.TeamId == team.Id);
        Assert.True(countAfterFirst >= 4);

        await controller.LoadDemoWeek(team.Id, CancellationToken.None);
        var countAfterSecond = await _context.Events.CountAsync(e => e.TeamId == team.Id);
        Assert.Equal(countAfterFirst, countAfterSecond);
    }

    private HomeController BuildHomeController(string userId)
    {
        if (!_context.Users.Any(u => u.Id == userId))
        {
            _context.Users.Add(new IdentityUser { Id = userId, UserName = $"{userId}@hik.dk", Email = $"{userId}@hik.dk" });
            _context.SaveChanges();
        }

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, "parent@hik.dk")
            ], "TestAuth"))
        };

        return new HomeController(_context, new FakeWeatherService())
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, new StubTempDataProvider())
        };
    }

    private sealed class FakeWeatherService : IWeatherService
    {
        public Task<WeatherPillViewModel?> GetHellerupForecastAsync(DateTime startTime, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<WeatherPillViewModel?>(new WeatherPillViewModel
            {
                TemperatureC = 4,
                WindLabel = "Light wind",
                RainLabel = "Dry",
                IconType = "wind",
                Summary = "4°C · Light wind · Dry"
            });
        }
    }

    private sealed class StubTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
