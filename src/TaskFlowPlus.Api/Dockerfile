FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

WORKDIR /src

COPY ["Directory.Build.props", "./"]
COPY ["src/TaskFlowPlus.Domain/TaskFlowPlus.Domain.csproj", "src/TaskFlowPlus.Domain/"]
COPY ["src/TaskFlowPlus.Application/TaskFlowPlus.Application.csproj", "src/TaskFlowPlus.Application/"]
COPY ["src/TaskFlowPlus.Infrastructure/TaskFlowPlus.Infrastructure.csproj", "src/TaskFlowPlus.Infrastructure/"]
COPY ["src/TaskFlowPlus.Api/TaskFlowPlus.Api.csproj", "src/TaskFlowPlus.Api/"]

RUN dotnet restore "src/TaskFlowPlus.Api/TaskFlowPlus.Api.csproj"

COPY . .

WORKDIR /src/src/TaskFlowPlus.Api
RUN dotnet publish "TaskFlowPlus.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "TaskFlowPlus.Api.dll"]

