var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/GetActiveSatellitesTleData", async () =>
{
    Console.WriteLine("fetched from");
    var streamReader = new StreamReader("dummy_data.txt");
    return await streamReader.ReadToEndAsync();
})
.WithName("GetWeatherForecast");

app.Run();