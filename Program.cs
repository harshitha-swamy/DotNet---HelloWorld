// ─── Program.cs (Minimal API style) ──────────────────────────
// In Laravel this would be routes/api.php + bootstrap/app.php
// In Minimal API — everything lives here, no separate controller files!

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // visit /swagger to test all endpoints
}

app.UseHttpsRedirection();

// ─────────────────────────────────────────────────────────────
// ROUTES — just like Laravel's routes/api.php
// Laravel:  Route::get('/hello', fn() => [...]);
// .NET:     app.MapGet("/hello", () => [...]);
// ─────────────────────────────────────────────────────────────

// GET /api/hello
// Laravel: Route::get('/api/hello', fn() => response()->json([...]));
app.MapGet("/api/hello", () =>
{
    return Results.Ok(new { message = "Hello from .NET!", framework = "ASP.NET Core" });
});

// GET /api/hello/greet/{name}
// Laravel: Route::get('/api/hello/greet/{name}', fn($name) => [...]);
app.MapGet("/api/hello/greet/{name}", (string name) =>
{
    if (string.IsNullOrEmpty(name))
        return Results.BadRequest(new { error = "Name cannot be empty" });

    return Results.Ok(new { message = $"Hello, {name}! Welcome to .NET 🎉" });
});

// POST /api/hello/echo
// Laravel: Route::post('/api/hello/echo', fn(Request $request) => [...]);
app.MapPost("/api/hello/echo", (EchoRequest request) =>
{
    return Results.Ok(new { you_sent = request.Message, length = request.Message.Length });
});

// GET /api/hello/status
app.MapGet("/api/hello/status", () =>
{
    return Results.Ok(new
    {
        status = "running",
        env    = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
        time   = DateTime.UtcNow
    });
});

app.Run();

// ─────────────────────────────────────────────────────────────
// DTO — defines the shape of incoming JSON body
// Laravel: $request->validate(['message' => 'required|string'])
// .NET:    define a class, framework maps it automatically
// ─────────────────────────────────────────────────────────────
public class EchoRequest
{
    public string Message { get; set; } = string.Empty;
}