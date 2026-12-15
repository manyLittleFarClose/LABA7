using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi;

const int N = 8;
var field = new int[N, N];

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Отдаём файлы из папки static
var staticFiles = new PhysicalFileProvider(
    Path.Combine(app.Environment.ContentRootPath, "static"));
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = staticFiles });
app.UseStaticFiles(new StaticFileOptions { FileProvider = staticFiles });

//app.MapGet("/", () => "Hello World!");
app.MapGet("/III", () => "GUI");    
app.MapGet("/OOO", () => "HUI");
app.MapGet("/field", () =>
{
    // Преобразуем int[,] в массив массивов, чтобы вернуть JSON вида [[0,0,...], ...]
    var rows = new int[N][];
    for (int i = 0; i < N; i++)
    {
        rows[i] = new int[N];
    }
    for(int i = 0; i < N; i++)
    {
        for(int j = 0; j < N; j++)
        {
            rows[i][j] = field[i, j];
        }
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


app.Run();