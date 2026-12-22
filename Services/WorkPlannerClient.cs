using System.Text.Json;
using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public class WorkPlannerClient : IWorkPlannerClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<WorkPlannerClient> _logger;

    public WorkPlannerClient(HttpClient http, IConfiguration config, ILogger<WorkPlannerClient> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    public async Task<WorkPlanResponse?> GetWorkPlanAsync(WorkPlanRequest request, CancellationToken ct = default)
    {
        var baseUrl = _config["Peers:WorkPlannerUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            _logger.LogWarning("Peers:WorkPlannerUrl не задан — вызов W пропущен");
            return null;
        }

        var url = $"{baseUrl.TrimEnd('/')}/api/v1/workplan/calculate";

        try
        {
            using var response = await _http.PostAsJsonAsync(url, request, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("W вернул {Status} на {Url}", (int)response.StatusCode, url);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<WorkPlanResponse>(cancellationToken: ct);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ошибка вызова W по {Url}", url);
            return null;
        }
    }
}