using BtnxApp.Components;
using BtnxApp.Models;
using BtnxApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5159") });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/api/user", (User user) =>
{
    if (user.Id <= 0) return Results.BadRequest("Id must be > 0");

    var added = UserStore.Users.TryAdd(user.Id, user);
    return added
        ? Results.Ok(user)
        : Results.Conflict("A user with that Id already exists.");
});

app.MapGet("/api/user/{id:int}", (int id) =>
{
    return UserStore.Users.TryGetValue(id, out var user)
        ? Results.Ok(user)
        : Results.NotFound();
});

app.MapPut("/api/user/{id:int}", (int id, User updated) =>
{
    if (id != updated.Id) return Results.BadRequest("Route id must match body Id.");

    if (!UserStore.Users.ContainsKey(id)) return Results.NotFound();

    UserStore.Users[id] = updated;
    return Results.Ok(updated);
});


app.Run();
