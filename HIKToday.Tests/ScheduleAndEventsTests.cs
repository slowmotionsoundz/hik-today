using System.Security.Claims;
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

        var result = await controller.Index(CancellationToken.None);

        var viewResult = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<TodayScreenViewModel>(viewResult.Model);
        var card = Assert.Single(vm.Events);
        Assert.Equal("Changed from XPS (was Kunst 1)", card.StatusBadgeText);
        Assert.Equal("4°C · Light wind · Dry", card.Weather?.Summary);
        Assert.True(vm.WeatherAvailable);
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

        var okResult = Assert.IsType<OkObjectResult>(result);
        var items = Assert.IsAssignableFrom<IEnumerable<object>>(okResult.Value);
        Assert.Single(items);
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

    private HomeController BuildHomeController(string userId)
    {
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
