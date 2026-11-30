using System.Reflection;
using HIKToday.Web.Controllers;
using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Tests;

public class TeamsAndRosterTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;

    public TeamsAndRosterTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        var t1 = new Team { Name = "HIK U14 T1", AgeGroup = "U14", XpsSourceName = "HIK U14 Drenge T1" };
        var t2 = new Team { Name = "HIK U14 T2", AgeGroup = "U14", XpsSourceName = "HIK U14 Drenge T2" };
        var pitch = new Pitch { Name = "Maglegårdsvej Kunst 2", Address = "Maglegårdsvej 12", IsOutdoor = true };
        _context.Teams.AddRange(t1, t2);
        _context.Pitches.Add(pitch);
        _context.SaveChanges();

        var ev = new ClubEvent
        {
            TeamId = t1.Id,
            PitchId = pitch.Id,
            Title = "Training",
            EventType = "Training",
            StartTime = DateTime.Today.AddHours(17),
            EndTime = DateTime.Today.AddHours(18).AddMinutes(30),
            Status = "Changed",
            XpsOriginalNote = "was Kunst 1",
            CoachNote = "Kunst 1 is frozen today."
        };
        _context.Events.Add(ev);
        _context.SaveChanges();

        _context.Attendances.AddRange(
            new Attendance { ClubEventId = ev.Id, VisitorId = "u1", PlayerName = "Oliver Hansen", Response = "Going" },
            new Attendance { ClubEventId = ev.Id, VisitorId = "u2", PlayerName = "Mikkel Krogh", Response = "NotGoing" });
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task TeamsController_Index_HighlightsMyTeamFromCookie()
    {
        var t1 = await _context.Teams.FirstAsync(t => t.Name == "HIK U14 T1");
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Cookie = $"{TeamsController.MyTeamCookieName}={t1.Id}";

        var controller = new TeamsController(_context)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var result = await controller.Index(CancellationToken.None);

        var viewResult = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<TeamsIndexViewModel>(viewResult.Model);
        Assert.Equal(2, vm.Teams.Count);
        Assert.True(vm.Teams.Single(t => t.Id == t1.Id).IsMyTeam);
        Assert.False(vm.Teams.Single(t => t.Name == "HIK U14 T2").IsMyTeam);
    }

    [Fact]
    public async Task TeamsController_CreateEditDelete_ManagesTeamsAndBlocksDeleteInUse()
    {
        var controller = new TeamsController(_context)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var createResult = await controller.Create(new Team
        {
            Name = "HIK U14 T3",
            AgeGroup = "U14",
            XpsSourceName = "HIK U14 Drenge T3"
        });
        Assert.IsType<RedirectToActionResult>(createResult);

        var t3 = await _context.Teams.FirstAsync(t => t.Name == "HIK U14 T3");
        var editResult = await controller.Edit(t3.Id, new Team
        {
            Id = t3.Id,
            Name = "HIK U14 T3 Updated",
            AgeGroup = "U14",
            XpsSourceName = "HIK U14 Drenge T3"
        });
        Assert.IsType<RedirectToActionResult>(editResult);

        var deleteUnused = await controller.Delete(t3.Id);
        Assert.IsType<RedirectToActionResult>(deleteUnused);
        Assert.Null(await _context.Teams.FindAsync(t3.Id));

        var t1InUse = await _context.Teams.FirstAsync(t => t.Name == "HIK U14 T1");
        var deleteInUse = await controller.Delete(t1InUse.Id);
        Assert.IsType<RedirectToActionResult>(deleteInUse);
        Assert.NotNull(await _context.Teams.FindAsync(t1InUse.Id));
    }

    [Fact]
    public async Task EventsController_Details_ReturnsRosterCountsAndWeather()
    {
        var ev = await _context.Events.FirstAsync();
        var controller = new EventsController(_context, weatherService: new FakeWeatherService());

        var result = await controller.Details(ev.Id, CancellationToken.None);

        var viewResult = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<EventDetailsViewModel>(viewResult.Model);
        Assert.Equal("HIK U14 T1", vm.TeamName);
        Assert.Equal(1, vm.GoingCount);
        Assert.Equal(1, vm.NotGoingCount);
        Assert.Equal(2, vm.Roster.Count);
        Assert.Equal("3°C · Light wind · Dry", vm.Weather?.Summary);
    }

    [Fact]
    public async Task EventsController_RemoveAttendance_DeletesRosterEntry()
    {
        var ev = await _context.Events.FirstAsync();
        var attendance = await _context.Attendances.FirstAsync(a => a.ClubEventId == ev.Id);
        var controller = new EventsController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var result = await controller.RemoveAttendance(attendance.Id, ev.Id);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Null(await _context.Attendances.FindAsync(attendance.Id));
    }

    [Fact]
    public void TeamsAndDetailsAuthorization_MatchesRoleRules()
    {
        var detailsAllowAnon = typeof(EventsController)
            .GetMethod(nameof(EventsController.Details))!
            .GetCustomAttribute<AllowAnonymousAttribute>();
        var teamsCreateAuth = typeof(TeamsController)
            .GetMethod(nameof(TeamsController.Create), Type.EmptyTypes)!
            .GetCustomAttribute<AuthorizeAttribute>();
        var teamsIndexAllowAnon = typeof(TeamsController)
            .GetMethod(nameof(TeamsController.Index))!
            .GetCustomAttribute<AllowAnonymousAttribute>();

        Assert.NotNull(detailsAllowAnon);
        Assert.NotNull(teamsIndexAllowAnon);
        Assert.NotNull(teamsCreateAuth);
        Assert.Equal("Coach,Admin", teamsCreateAuth.Roles);
    }

    private sealed class FakeWeatherService : IWeatherService
    {
        public Task<WeatherPillViewModel?> GetHellerupForecastAsync(DateTime startTime, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<WeatherPillViewModel?>(new WeatherPillViewModel
            {
                TemperatureC = 3,
                WindLabel = "Light wind",
                RainLabel = "Dry",
                IconType = "wind",
                Summary = "3°C · Light wind · Dry"
            });
        }
    }

    private sealed class StubTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
