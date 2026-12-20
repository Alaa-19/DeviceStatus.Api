using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<DeviceStatusContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DeviceStatus")));

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var computers = new List<Computer>
{
    new Computer { Name = "PC01", Status = ComputerStatus.Online, MacAddress = "00:1A:2B:3C:4D:5E", Manufacturer = "Dell", Model = "Dell Pro", LastSeen = new DateTime(2026, 9, 15)},
    new Computer { Name = "PC02", Status = ComputerStatus.Offline, MacAddress = "00:1B:2B:3C:4D:5E", Manufacturer = "Dell", Model = "Dell Pro", LastSeen = new DateTime(2026, 10, 20)},
    new Computer { Name = "PC03", Status = ComputerStatus.Unknown, MacAddress = "00:1C:2B:3C:4D:5E", Manufacturer = "Dell", Model = "Dell Pro", LastSeen = new DateTime(2026, 9, 25)},
    new Computer { Name = "PC04", Status = ComputerStatus.InRepair, MacAddress = "00:1B:2A:3D:4A:5E", Manufacturer = "Dell", Model = "Dell Pro", LastSeen = new DateTime(2026, 8, 20)},
    new Computer { Name = "PC05", Status = ComputerStatus.Offline, MacAddress = "00:2E:2A:3D:4A:5E", Manufacturer = "HP", Model = "High Tower", LastSeen = new DateTime(2026, 11, 20)},
};

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DeviceStatusContext>();
    db.Database.Migrate();
    if (!db.Computers.Any())
    {
        db.Computers.AddRange(computers);
        db.SaveChanges();
    }
}

app.MapGet("/computers/{name}", async (string name, DeviceStatusContext db) =>
{
    var pc = await db.Computers.FirstOrDefaultAsync(p => p.Name == name);
    if (pc is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(pc);
});

app.MapGet("/computers", async (string? status, DeviceStatusContext db) =>
{
    if (status is null)
    {
        return Results.Ok(await db.Computers.ToListAsync());
    }
    var statuses = Enum.GetNames<ComputerStatus>();
    if (!statuses.Contains(status, StringComparer.OrdinalIgnoreCase))
    {
        return Results.BadRequest($"Invalid status. Valid values: {string.Join(", ", statuses)}");
    }
    var statusValue = Enum.Parse<ComputerStatus>(status, true);
    return Results.Ok(await db.Computers.Where(pc => pc.Status == statusValue).ToListAsync());
});

app.MapGet("/hello", () => "DeviceStatus API is running").WithName("hello");

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");





app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
