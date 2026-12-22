using lab7;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi;
using System.Text.Json;

const int N = 8;
var field = new int[N, N];
var figures = new Dictionary<string, Figure>();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});

// ПРАВИЛЬНАЯ настройка для Minimal API
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var staticFiles = new PhysicalFileProvider(
    Path.Combine(app.Environment.ContentRootPath, "static"));
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = staticFiles });
app.UseStaticFiles(new StaticFileOptions { FileProvider = staticFiles });

app.MapGet("/field", () =>
{
    var rows = new int[N][];
    for (int i = 0; i < N; i++)
    {
        rows[i] = new int[N];
        for (int j = 0; j < N; j++)
            rows[i][j] = field[i, j];
    }
    return Results.Ok(rows);
});

app.MapGet("/cell/{x:int}/{y:int}", (int x, int y) =>
{
    if (x < 0 || x >= N || y < 0 || y >= N)
        return Results.BadRequest(new { error = "x/y вне диапазона 0..7" });
    return Results.Ok(field[x, y]);
});

app.MapDelete("/cell/{x:int}/{y:int}", (int x, int y) =>
{
    if (x < 0 || x >= N || y < 0 || y >= N)
        return Results.BadRequest(new { error = "x/y вне диапазона 0..7" });
    field[x, y] = 0;
    return Results.Ok(new { x, y, v = 0 });
});

app.MapPut("/cell/{x:int}/{y:int}", (int x, int y, [Microsoft.AspNetCore.Mvc.FromBody] int v) =>
{
    if (x < 0 || x >= N || y < 0 || y >= N)
        return Results.BadRequest(new { error = "x/y вне диапазона 0..7" });
    field[x, y] = v;
    return Results.Ok(new { x, y, v });
});

app.MapPost("/figure/{id}", (string id, Figure body) =>
{
    if (figures.ContainsKey(id))
        return Results.BadRequest(new { error = $"Фигура {id} уже есть в словаре" });
    body.Id = id;
    figures[id] = body;
    return Results.Ok(body);
});

app.MapPut("/figure/{id}", (string id, Figure body) =>
{
    if (!figures.TryGetValue(id, out var figure))
        return Results.BadRequest(new { error = $"фигуры {id} нет в словаре" });

    figure.X = body.X;
    figure.Y = body.Y;
    figure.Type = body.Type;
    return Results.Ok(figure);
});

app.MapDelete("/figure/{id}", (string id) =>
{
    if (!figures.ContainsKey(id))
        return Results.BadRequest(new { error = $"Фигуры {id} нет в словаре" });
    figures.Remove(id);
    return Results.Ok(new { deleted = id });
});

app.MapGet("/figure/{id}", (string id) =>
{
    if (!figures.TryGetValue(id, out var figure))
        return Results.BadRequest(new { error = $"фигуры {id} нет в словаре" });
    return Results.Ok(figure);
});

app.MapGet("/figure", () => Results.Ok(figures.Values.ToList()));

app.Run();