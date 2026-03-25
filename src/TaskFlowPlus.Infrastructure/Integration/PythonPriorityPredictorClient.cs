using System.Net.Http.Json;
using TaskFlowPlus.Application.Tasks.Interfaces;
using TaskFlowPlus.Domain;

namespace TaskFlowPlus.Infrastructure.Integration;

public class PythonPriorityPredictorClient : IPriorityPredictorClient
{
  private readonly HttpClient _httpClient;
  private readonly ILogger<PythonPriorityPredictorClient> _logger;

  public PythonPriorityPredictorClient(HttpClient httpClient, ILogger<PythonPriorityPredictorClient> logger)
  {
    _httpClient = httpClient;
    _logger = logger;
  }

  public async Task<TaskPriority> PredictPriorityAsync(
    DateTime deadline,
    string? title,
    string? description,
    CancellationToken cancellationToken)
  {
    // The python service contract requires only `deadline`.
    var payload = new
    {
      deadline = deadline.ToString("yyyy-MM-dd"),
      title,
      description
    };

    using var response = await _httpClient.PostAsJsonAsync("/predict", payload, cancellationToken);
    var content = await response.Content.ReadAsStringAsync(cancellationToken);

    if (!response.IsSuccessStatusCode)
    {
      _logger.LogWarning(
        "Python predict returned {StatusCode}. Body: {Body}",
        (int)response.StatusCode,
        content);

      response.EnsureSuccessStatusCode();
    }

    var parsed = System.Text.Json.JsonSerializer.Deserialize<PredictResponse>(content, new System.Text.Json.JsonSerializerOptions
    {
      PropertyNameCaseInsensitive = true
    });

    if (parsed is null || string.IsNullOrWhiteSpace(parsed.Priority))
    {
      throw new InvalidOperationException("Python predict response missing `priority`.");
    }

    return ParsePriority(parsed.Priority);
  }

  private static TaskPriority ParsePriority(string priority)
  {
    return priority.Trim().ToLowerInvariant() switch
    {
      "low" => TaskPriority.Low,
      "medium" => TaskPriority.Medium,
      "high" => TaskPriority.High,
      _ => throw new InvalidOperationException($"Unknown priority '{priority}'.")
    };
  }

  private sealed class PredictResponse
  {
    public string? Priority { get; set; }
  }
}

