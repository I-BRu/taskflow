using System.Text.Json.Serialization;
using FluentValidation.AspNetCore;
using FluentValidation.DependencyInjectionExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Polly.Extensions.Http;
using System.Net.Http;
using TaskFlowPlus.Application;
using TaskFlowPlus.Application.Tasks;
using TaskFlowPlus.Application.Tasks.Interfaces;
using TaskFlowPlus.Infrastructure;
using TaskFlowPlus.Infrastructure.Integration;
using TaskFlowPlus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using TaskFlowPlus.Api.Middleware;
using TaskFlowPlus.Api.Validation;
using TaskFlowPlus.Api.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
  // Use our exception middleware to translate exceptions into ProblemDetails.
  options.ReturnHttpNotAcceptable = false;
});

builder.Services.AddTransient<ExceptionHandlingMiddleware>();

builder.Services
  .AddEndpointsApiExplorer()
  .AddSwaggerGen(c =>
  {
    c.SwaggerDoc("v1", new() { Title = "TaskFlow+ API", Version = "v1" });

    // Enable Bearer auth in Swagger UI.
    var bearerScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
      Name = "Authorization",
      Description = "Enter 'Bearer {token}'",
      In = Microsoft.OpenApi.Models.ParameterLocation.Header,
      Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
      Scheme = "bearer",
      BearerFormat = "JWT"
    };

    c.AddSecurityDefinition("Bearer", bearerScheme);
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
      {
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
          Reference = new Microsoft.OpenApi.Models.OpenApiReference
          {
            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
            Id = "Bearer"
          }
        },
        new string[] { }
      }
    });
  });

// JSON: serialize enums as strings.
builder.Services.Configure<JsonOptions>(options =>
{
  options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.Configure<TaskServiceOptions>(builder.Configuration.GetSection("TaskService"));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();

// JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtSettings>(jwtSection);

var jwtSettings = jwtSection.Get<JwtSettings>()
  ?? throw new InvalidOperationException("Missing Jwt settings.");

var key = Convert.FromBase64String(jwtSettings.Secret);
builder.Services
  .AddAuthentication(options =>
  {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
  })
  .AddJwtBearer(options =>
  {
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = new SymmetricSecurityKey(key),
      ValidateIssuer = true,
      ValidIssuer = jwtSettings.Issuer,
      ValidateAudience = true,
      ValidAudience = jwtSettings.Audience,
      ValidateLifetime = true,
      ClockSkew = TimeSpan.FromSeconds(30)
    };
  });

builder.Services.AddAuthorization(options =>
{
  options.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();
});

// Python predictor client with retry.
var pythonOptions = builder.Configuration.GetSection(PythonPriorityPredictorOptions.SectionName).Get<PythonPriorityPredictorOptions>()
  ?? new PythonPriorityPredictorOptions();

builder.Services.AddHttpClient<IPriorityPredictorClient, PythonPriorityPredictorClient>(client =>
{
  client.BaseAddress = new Uri(pythonOptions.BaseUrl.TrimEnd('/') + "/");
  client.Timeout = TimeSpan.FromSeconds(pythonOptions.TimeoutSeconds);
})
  .AddPolicyHandler(GetRetryPolicy());

var app = builder.Build();

// Create schema on startup. In real environments you should use EF migrations.
using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
  await db.Database.EnsureCreatedAsync();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

// Avoid forcing HTTPS redirects in containerized setups unless configured explicitly.
if (!app.Environment.IsProduction())
{
  app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
  // Retry transient failures only (network errors, 5xx, etc.)
  return HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(
      retryCount: 3,
      sleepDurationProvider: attempt => TimeSpan.FromMilliseconds(200 * attempt)
    );
}

// Required for some tooling (e.g., EF Core design-time services) when using top-level statements.
public partial class Program { }

