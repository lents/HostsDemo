# Lesson 1: ASP.NET Core Hosting Demo

This repository contains the code for the "Hosting Models in ASP.NET Core" lesson. It demonstrates the key concepts of hosting, including the Generic Host, background services, Kestrel, IIS, and NGINX.

## File Structure

- `MyWebApp/`: The main ASP.NET Core Web API project.
  - `Program.cs`: The application entry point, demonstrating the **Generic Host** and registration of a background service.
  - `Services/MinuteLoggerService.cs`: An implementation of `IHostedService` for running **background tasks**.
  - `appsettings.json`: Contains configuration for **Kestrel**.
  - `MyWebApp.csproj`: The project file, showing the `AspNetCoreHostingModel` property for **IIS hosting**.
  - `Controllers/`: Contains a sample API controller.
- `nginx.conf`: A sample configuration file for setting up **NGINX as a reverse proxy**.
- `ASPIRE_NOTES.md`: An explanation of **.NET Aspire** concepts.

## How to Use This Demo

### 1. Generic Host (`Program.cs`)

Open `MyWebApp/Program.cs` to see the modern `.NET` host builder.

- `WebApplication.CreateBuilder(args)` sets up the "Generic Host."
- It automatically configures logging, dependency injection, and configuration sources (`appsettings.json`, environment variables).
- It sets Kestrel as the default server and includes IIS integration.

### 2. Background Tasks (`MinuteLoggerService.cs`)

- The `MinuteLoggerService` is registered in `Program.cs` via `builder.Services.AddHostedService<MinuteLoggerService>()`.
- This service inherits from `BackgroundService` and runs a continuous loop, logging a message every 10 seconds.
- When you run the application, you will see its output in the console, demonstrating a long-running background task independent of user requests.

### 3. Kestrel Configuration (`appsettings.json`)

- Open `MyWebApp/appsettings.json`.
- The `"Kestrel"` section shows how to configure server endpoints.
- In this example, we've configured Kestrel to listen on `http://localhost:5000` and `https://localhost:5001`.

### 4. IIS Hosting (`MyWebApp.csproj` and `web.config`)

- Open `MyWebApp/MyWebApp.csproj`.
- The `<AspNetCoreHostingModel>InProcess</AspNetCoreHostingModel>` property controls how IIS hosts the application.
  - **`InProcess` (Default):** The app runs inside the IIS worker process (`w3wp.exe`) for maximum performance. Kestrel's transport is replaced by the IIS HTTP Server.
  - **`OutOfProcess`:** The app runs in a separate `dotnet.exe` process, and IIS acts as a reverse proxy, forwarding requests to Kestrel.
- When you publish the project, a `web.config` file is generated to configure the **ASP.NET Core Module (ANCM)** in IIS.

### 5. NGINX Reverse Proxy (`nginx.conf`)

- Open `nginx.conf`.
- This file shows a basic configuration for NGINX to act as a reverse proxy.
- **`upstream my_app`**: Defines the location of our application (running on Kestrel at `http://127.0.0.1:5000`).
- **`server { ... }`**: Configures NGINX to listen for public traffic (on port 80) and forward it to our application using `proxy_pass`.
- This setup is standard for production Linux deployments and provides benefits like load balancing, SSL termination, and serving static files.

### 6. .NET Aspire (`ASPIRE_NOTES.md`)

- Open `ASPIRE_NOTES.md` for a conceptual overview of .NET Aspire.
- Aspire is not just a hosting model but a full stack for building and managing distributed applications, simplifying local development, service discovery, and observability.
