using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// ── Middleware pipeline (order matters) ──────────────────────────────────────
// 1. Error handling — outermost so it catches exceptions from everything below
// 2. Authentication — validate token before reaching any endpoint
// 3. Logging — closest to endpoints, captures the final status code
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<LoggingMiddleware>();

// ── Endpoints ─────────────────────────────────────────────────────────────────

var users = new List<User>
{
    new(1, "Alice Johnson", "alice@techhive.com", "Engineering"),
    new(2, "Bob Smith",     "bob@techhive.com",   "HR")
};
int nextId = 3;

app.MapGet("/api/users", () => users);

app.MapGet("/api/users/{id}", (int id) =>
    users.Find(u => u.Id == id) is User user ? Results.Ok(user) : Results.NotFound());

app.MapPost("/api/users", (User user) =>
{
    user = user with { Id = nextId++ };
    users.Add(user);
    return Results.Created($"/api/users/{user.Id}", user);
});

app.MapPut("/api/users/{id}", (int id, User updated) =>
{
    var index = users.FindIndex(u => u.Id == id);
    if (index < 0) return Results.NotFound();
    users[index] = updated with { Id = id };
    return Results.Ok(users[index]);
});

app.MapDelete("/api/users/{id}", (int id) =>
{
    var user = users.Find(u => u.Id == id);
    if (user is null) return Results.NotFound();
    users.Remove(user);
    return Results.NoContent();
});

// Test endpoint to verify error-handling middleware
app.MapGet("/api/boom", () => { throw new InvalidOperationException("Test exception"); });

app.Run();

record User(int Id, string Name, string Email, string Department);
