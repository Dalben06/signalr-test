using System.Diagnostics;
using Microsoft.AspNetCore.SignalR.Client;

// Uso: dotnet run --project src/Client -- https://meu-servidor.com
var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5080";
var hubUrl = $"{baseUrl.TrimEnd('/')}/chat";

string[] messages = ["Olá, servidor!", "Testando conexão", "Está me ouvindo?", "Mensagem aleatória", "Ping do cliente"];

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

await using var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<string>("ReceiveMessage", text => Log($"<- servidor: {text}"));
connection.Reconnecting += _ => { Log("conexão caiu, reconectando..."); return Task.CompletedTask; };
connection.Reconnected += _ => { Log("reconectado"); return Task.CompletedTask; };
connection.Closed += _ => { Log("conexão encerrada"); cts.Cancel(); return Task.CompletedTask; };

try
{
    Log($"conectando em {hubUrl}");
    await connection.StartAsync(cts.Token);
    Log("conectado (Ctrl+C para sair)");

    while (true)
    {
        if (connection.State == HubConnectionState.Connected)
            await SendRandomMessageAsync();
        await Task.Delay(TimeSpan.FromSeconds(3), cts.Token);
    }
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    return 0;
}
catch (Exception ex)
{
    Log($"falha ao conectar: {ex.Message}");
    return 1;
}

async Task SendRandomMessageAsync()
{
    var text = $"{Random.Shared.GetItems(messages, 1)[0]} #{Random.Shared.Next(1000)}";
    Log($"-> enviando: {text}");
    try
    {
        var watch = Stopwatch.StartNew();
        var reply = await connection.InvokeAsync<string>("SendMessage", text, cts.Token);
        Log($"   confirmado em {watch.ElapsedMilliseconds} ms: {reply}");
    }
    catch (Exception ex) when (!cts.IsCancellationRequested)
    {
        // A conexão pode cair no meio do envio; a reconexão automática cuida do resto.
        Log($"   falha no envio: {ex.Message}");
    }
}

static void Log(string message) => Console.WriteLine($"{DateTime.Now:HH:mm:ss} {message}");
