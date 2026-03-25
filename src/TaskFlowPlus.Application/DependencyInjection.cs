using TaskFlowPlus.Application.Tasks;
using TaskFlowPlus.Application.Tasks.Interfaces;

namespace TaskFlowPlus.Application;

public static class DependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    services.AddScoped<ITaskService, TaskService>();
    return services;
  }
}

