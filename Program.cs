using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5018/rates")
    .WithAutomaticReconnect()
    .Build();

connection.On<decimal, decimal>("RatesUpdated", (usd, gbp) =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] USD/EUR: {usd:F4} | GBP/EUR: {gbp:F4}");
});

try
{
    await connection.StartAsync();
    Console.WriteLine("Connected Press Ctrl+C to exit");
    await Task.Delay(Timeout.Infinite);
}
catch (HttpRequestException)
{
    Console.WriteLine("Cannot connect Start server first");
}
