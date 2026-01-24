var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddSingleton<SimWeb.Services.GameService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// API endpoint for auto-play
app.MapPost("/api/nextTurn", (SimWeb.Services.GameService gameService) =>
{
    gameService.EnsureInitialized();
    var success = gameService.NextTurn();
    return Results.Json(gameService.GetMapState());
});

app.MapGet("/api/state", (SimWeb.Services.GameService gameService) =>
{
    gameService.EnsureInitialized();
    return Results.Json(gameService.GetMapState());
});

app.MapPost("/api/game/start-custom", async (HttpContext context, SimWeb.Services.GameService gameService) =>
{
    try
    {
        using var reader = new StreamReader(context.Request.Body);
        var body = await reader.ReadToEndAsync();
        Console.WriteLine($"Received body: {body}");
        
        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var chars = System.Text.Json.JsonSerializer.Deserialize<List<CharacterRequest>>(body, options);
        Console.WriteLine($"Parsed chars: {chars?.Count ?? 0}");
        
        if (chars != null && chars.Count >= 2)
        {
            var characters = chars.Select(c => (c.type ?? "", c.name ?? "")).ToList();
            Console.WriteLine($"Characters to add: {string.Join(", ", characters.Select(c => c.Item1))}");
            gameService.StartCustomGame(characters);
            Console.WriteLine("Game started successfully!");
            return Results.Ok();
        }
        Console.WriteLine("Not enough characters");
        return Results.BadRequest("Invalid characters list");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        return Results.BadRequest(ex.Message);
    }
});

app.Run();

record CharacterRequest(string? type, string? name);
