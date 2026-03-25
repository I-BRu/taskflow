using Microsoft.EntityFrameworkCore;
using TaskFlowPlus.Application.Tasks.Interfaces;
using TaskFlowPlus.Infrastructure.Integration;
using TaskFlowPlus.Infrastructure.Persistence;
using TaskFlowPlus.Infrastructure.Repositories;

namespace TaskFlowPlus.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("TaskFlow")
      ?? throw new InvalidOperationException("Missing connection string 'TaskFlow'.");

    services.AddDbContext<TaskFlowDbContext>(options =>
    {
      options.UseSqlServer(connectionString, sqlOptions =>
      {
        sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
      });
    });

    services.AddScoped<ITaskRepository, TaskRepository>();

    // IPriorityPredictorClient is wired from Api with IHttpClientFactory (for retry/policies).
    services.Configure<PythonPriorityPredictorOptions>(configuration.GetSection(PythonPriorityPredictorOptions.SectionName));

    return services;
  }
}

