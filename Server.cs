using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

var app = builder.Build();
app.MapHub<RatesHub>("/rates");
app.MapGet("/", () => "Currency server is running");
app.Urls.Add("http://localhost:5018");

await app.StartAsync();

var hub = app.Services.GetRequiredService<IHubContext<RatesHub>>();
Random random = new Random();

while (!app.Lifetime.ApplicationStopping.IsCancellationRequested)
{
    decimal usd = random.Next(9000, 9501) / 10000m;
    decimal gbp = random.Next(11500, 12001) / 10000m;

    await hub.Clients.All.SendAsync("RatesUpdated", usd, gbp);
    await Task.Delay(2000);
}

await app.StopAsync();
