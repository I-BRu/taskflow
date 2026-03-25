namespace TaskFlowPlus.Infrastructure.Integration;

public class PythonPriorityPredictorOptions
{
  public const string SectionName = "PythonPriorityPredictor";

  public string BaseUrl { get; set; } = "http://localhost:8000";

  public string PredictPath { get; set; } = "/predict";

  public int TimeoutSeconds { get; set; } = 5;
}

