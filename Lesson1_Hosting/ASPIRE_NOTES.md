# .NET Aspire Overview

.NET Aspire is not just a hosting model; it's an opinionated, cloud-ready stack for building observable, production-ready, distributed applications.

## Key Components of a .NET Aspire Project

A typical .NET Aspire solution includes the following projects:

### 1. AppHost Project (`MyWebApp.AppHost`)

This is a console application that orchestrates the different parts of your distributed application. It defines which projects, containers, and executables are part of your app and how they connect to each other.

**Example `Program.cs` in `AppHost`:**

```csharp
var builder = DistributedApplication.CreateBuilder(args);

// Add a reference to a database container (e.g., Redis).
var cache = builder.AddRedis("cache");

// Add the main web application project.
var apiService = builder.AddProject<Projects.MyWebApp_ApiService>("apiservice");

// Build and run the application.
// This will start the API service and the Redis container.
builder.Build().Run();
```

### 2. ServiceDefaults Project (`MyWebApp.ServiceDefaults`)

This is a shared class library that contains default configurations for resilience, service discovery, and telemetry (logging, metrics, tracing). It's referenced by your other projects to ensure consistency.

**Example `Extensions.cs` in `ServiceDefaults`:**

```csharp
public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
{
    // Configures OpenTelemetry for observability.
    builder.AddOpenTelemetry();

    // Configures default health checks.
    builder.Services.AddServiceDiscovery();
    builder.Services.ConfigureHttpClientDefaults(http =>
    {
        // Adds resilience policies like retries and circuit breakers.
        http.AddStandardResilienceHandler();
    });

    return builder;
}
```

## The Aspire Dashboard

When you run an Aspire application, it launches a powerful dashboard that gives you a real-time view of your application's:
- **Projects and Containers**: See what's running and their status.
- **Logs**: View aggregated logs from all your services in one place.
- **Traces**: Analyze distributed traces to understand request flows.
- **Metrics**: Monitor performance metrics for your services.

This makes local development and debugging of microservices significantly easier.
