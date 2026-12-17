using System.Text;

namespace HIKToday.Web.Services;

/// <summary>
/// Sends an optional phone push alert when a new user registers.
/// </summary>
public interface ISignupNotificationService
{
    Task NotifyNewSignupAsync(string email, IEnumerable<string> roles, CancellationToken cancellationToken = default);
}

/// <summary>
/// Posts signup alerts to an ntfy.sh topic configured in Notifications:NtfyTopic.
/// </summary>
public class NtfySignupNotificationService : ISignupNotificationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<NtfySignupNotificationService> _logger;

    public NtfySignupNotificationService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<NtfySignupNotificationService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task NotifyNewSignupAsync(string email, IEnumerable<string> roles, CancellationToken cancellationToken = default)
    {
        var topic = _configuration["Notifications:NtfyTopic"]?.Trim();
        if (string.IsNullOrWhiteSpace(topic))
        {
            return;
        }

        var appUrl = _configuration["Notifications:AppBaseUrl"]?.TrimEnd('/') ?? "https://hik-today.fly.dev";
        var roleList = string.Join(", ", roles);
        var body = $"{email} signed up ({roleList}). Tap to open Roles.";

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"https://ntfy.sh/{Uri.EscapeDataString(topic)}")
            {
                Content = new StringContent(body, Encoding.UTF8, "text/plain")
            };
            request.Headers.Add("Title", "New HIK Today signup");
            request.Headers.Add("Click", $"{appUrl}/Users");
            request.Headers.Add("Tags", "soccer");

            await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send ntfy signup alert for {Email}", email);
        }
    }
}
