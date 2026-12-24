# SignalR Test

Teste simples de comunicação em tempo real com SignalR em .NET 10.

- `src/Server`: servidor ASP.NET Core, com o hub em `/chat`. Envia uma mensagem aleatória a todos os clientes a cada 5 s.
- `src/Client`: aplicação de console. Envia uma mensagem aleatória a cada 3 s e mostra a confirmação do servidor.

## Rodar localmente

```sh
dotnet run --project src/Server
dotnet run --project src/Client   # em outro terminal
```

Ou o servidor em Docker: `docker compose up --build --detach --wait`.

`GET /health/ready` informa se o servidor está no ar e de qual commit ele foi gerado.

## Publicar o servidor

Cada push na `main` que passa no CI publica a imagem `ghcr.io/dalben06/signalr-test`, com a tag do commit e a tag `dev`:

```sh
docker run --rm -p 8080:8080 ghcr.io/dalben06/signalr-test:dev
```

Se houver um proxy na frente, ele precisa permitir WebSockets.

## Apontar o cliente para o servidor publicado

```sh
dotnet run --project src/Client -- https://meu-servidor.com
```

O hub não tem autenticação: serve apenas para teste.
