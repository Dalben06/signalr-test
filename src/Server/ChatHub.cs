using Microsoft.AspNetCore.SignalR;

namespace SignalRTest.Server;

public class ChatHub(ILogger<ChatHub> logger) : Hub
{
    // Chamado pelo cliente. O retorno confirma que a mensagem chegou ao servidor.
    public string SendMessage(string text)
    {
        logger.LogInformation("[{Id}] cliente disse: {Text}", Context.ConnectionId, text);
        return $"recebi \"{text}\"";
    }

    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("[{Id}] conectou", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation("[{Id}] desconectou", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
