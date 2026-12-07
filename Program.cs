using BmiBlazorApp.Components;
using BmiBlazorApp.Services;
using BmiBlazorApp.Hubs;
using BmiBlazorApp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<BmiService>();
builder.Services.AddSignalR();
builder.Services.AddSingleton<MessagePublisher>();
builder.Services.AddHostedService<RabbitMqConsumerService>();

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION")
    ?? "Host=localhost;Port=5432;Database=appdb;Username=postgres;Password=postgres";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
// app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<BmiHub>("/bmihub");

app.MapGet("/items", async (AppDbContext db) =>
    await db.Items.ToListAsync());

app.MapPost("/send", async (MessagePublisher publisher, string text) =>
{
    await publisher.PublishAsync(text);
    return Results.Ok($"Сообщение отправлено: {text}");
});

app.Run();
