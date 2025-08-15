using MyWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Section: What CreateDefaultBuilder does ---
// 1. Configuration: Sets up config from appsettings.json, environment variables, command line.
//    - builder.Configuration...
// 2. Logging: Configures logging to Console, Debug, EventSource.
//    - builder.Logging...
// 3. DI Container: Sets up the dependency injection container.
//    - builder.Services...
// 4. Kestrel: Configures Kestrel as the default web server.
// 5. IIS Integration: Configures IIS integration.

// Add services to the DI container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- Section: IHostedService ---
// Register our custom background service.
builder.Services.AddHostedService<MinuteLoggerService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
