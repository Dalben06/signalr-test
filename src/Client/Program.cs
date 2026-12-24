using System.Diagnostics;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5080";
if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var origin)
    || (origin.Scheme != Uri.UriSchemeHttp && origin.Scheme != Uri.UriSchemeHttps)
    || origin.AbsolutePath != "/"
    || origin.Query.Length != 0
    || origin.Fragment.Length != 0
    || origin.UserInfo.Length != 0)
{
    Console.Error.WriteLine("Provide an HTTP or HTTPS server origin, without a path or credentials.");
    return 2;
}

var hubUrl = new Uri(origin, "/chat");
var clientId = Environment.GetEnvironmentVariable("CF_ACCESS_CLIENT_ID");
var clientSecret = Environment.GetEnvironmentVariable("CF_ACCESS_CLIENT_SECRET");
var hasClientId = !string.IsNullOrWhiteSpace(clientId);
var hasClientSecret = !string.IsNullOrWhiteSpace(clientSecret);
if (hasClientId != hasClientSecret || (hasClientId && origin.Scheme != Uri.UriSchemeHttps))
{
    Console.Error.WriteLine("Cloudflare Access requires both service token values and an HTTPS server origin.");
    return 2;
}

string[] messages = ["Olá, servidor!", "Testando conexão", "Está me ouvindo?", "Mensagem aleatória", "Ping do cliente"];

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

await using var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl, options =>
    {
        options.Transports = HttpTransportType.WebSockets;
        if (hasClientId)
        {
            options.Headers["CF-Access-Client-Id"] = clientId!;
            options.Headers["CF-Access-Client-Secret"] = clientSecret!;
            options.HttpMessageHandlerFactory = handler =>
            {
                if (handler is HttpClientHandler httpHandler)
                    httpHandler.AllowAutoRedirect = false;
                return handler;
            };
        }
    })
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
