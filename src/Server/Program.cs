using System.Reflection;
using SignalRTest.Server;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddHostedService<RandomMessageSender>();

// "1.0.0+<commit>": o commit entra no build da imagem (Dockerfile, GIT_COMMIT).
var commit = Assembly.GetExecutingAssembly()
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+').ElementAtOrDefault(1) ?? "local";

var app = builder.Build();
app.MapGet("/", () => "SignalR server no ar. Hub em /chat");
app.MapGet("/health/ready", () => new { status = "ok", commit });
app.MapHub<ChatHub>("/chat");
app.Run();
