using System.Net.Mime;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TaskFlowPlus.Application.Tasks.Exceptions;

namespace TaskFlowPlus.Api.Middleware;

public class ExceptionHandlingMiddleware : IMiddleware
{
  private readonly ILogger<ExceptionHandlingMiddleware> _logger;

  public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
  {
    _logger = logger;
  }

  public async Task InvokeAsync(HttpContext context, RequestDelegate next)
  {
    try
    {
      await next(context);
    }
    catch (Exception ex)
    {
      await HandleExceptionAsync(context, ex);
    }
  }

  private async Task HandleExceptionAsync(HttpContext context, Exception ex)
  {
    context.Response.ContentType = MediaTypeNames.Application.Json;

    var (statusCode, problem) = ex switch
    {
      TaskNotFoundException notFound => (
        StatusCodes.Status404NotFound,
        new ProblemDetails
        {
          Title = "Not Found",
          Status = StatusCodes.Status404NotFound,
          Detail = notFound.Message,
        }),

      ValidationException validation => (
        StatusCodes.Status400BadRequest,
        CreateValidationProblem(validation)),

      _ => (
        StatusCodes.Status500InternalServerError,
        new ProblemDetails
        {
          Title = "Internal Server Error",
          Status = StatusCodes.Status500InternalServerError,
          Detail = "An unexpected error occurred."
        })
    };

    if (statusCode >= 500)
    {
      _logger.LogError(ex, "Unhandled exception");
    }
    else
    {
      _logger.LogInformation(ex, "Handled exception");
    }

    context.Response.StatusCode = statusCode;
    await context.Response.WriteAsJsonAsync(problem);
  }

  private static ProblemDetails CreateValidationProblem(ValidationException validation)
  {
    var problem = new ProblemDetails
    {
      Title = "Validation Failed",
      Status = StatusCodes.Status400BadRequest,
      Detail = "One or more validation errors occurred."
    };

    problem.Extensions["errors"] = validation.Errors
      .GroupBy(e => e.PropertyName)
      .ToDictionary(
        g => g.Key,
        g => g.Select(e => e.ErrorMessage).ToArray()
      );

    return problem;
  }
}

