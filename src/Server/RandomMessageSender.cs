using Microsoft.AspNetCore.SignalR;

namespace SignalRTest.Server;

// Envia mensagens por iniciativa do servidor, sem o cliente pedir.
public class RandomMessageSender(IHubContext<ChatHub> hub) : BackgroundService
{
    private static readonly string[] Messages =
        ["Tudo certo por aqui", "Servidor na escuta", "Alguém aí?", "Hora do café", "Ping do servidor"];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var text = $"{Random.Shared.GetItems(Messages, 1)[0]} #{Random.Shared.Next(1000)}";
            await hub.Clients.All.SendAsync("ReceiveMessage", text, stoppingToken);
        }
    }
}
