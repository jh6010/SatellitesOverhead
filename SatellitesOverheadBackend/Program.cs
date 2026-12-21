using SatellitesOverheadBackend.Controllers;
using SatellitesOverheadBackend.Repositories;
using SatellitesOverheadBackend.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ISatelliteDataFetcher, CelestrackSatelliteDataFetcher>();
builder.Services.AddSingleton<ISatelliteDataLogger, SatelliteDataLogger>();
builder.Services.AddSingleton<SatelliteDataManager>();
builder.Services.AddSingleton<SatelliteDataServices>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();
app.Run();