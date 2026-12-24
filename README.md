# SignalR Test

A .NET 10 smoke test for real-time communication. The ASP.NET Core server broadcasts a message every five seconds. The console client invokes the `/chat` hub every three seconds and logs the server's reply. The client negotiates normally and requires WebSockets.

## Run locally

Run the commands in separate terminals.

```sh
dotnet run --project src/Server
dotnet run --project src/Client
```

To start the server in Docker, run `docker compose up --build --detach --wait`. The Compose port is bound to loopback. `GET /health/ready` reports readiness and the source commit.

## Prepare the private pilot

CI publishes the Linux amd64 server image to `ghcr.io/dalben06/signalr-test` after a successful push to `main`. Use the digest from the successful publish job for the pilot, then check the running commit at the origin's readiness endpoint. If the package requires authentication, use the host's read-only registry credential.

On the Droplet, attach the server to the private container network shared with the Tunnel connector. Keep the readiness endpoint internal and configure the connector to verify the origin HTTPS certificate. Protect `runner-pilot.devdalben.com` with a Cloudflare Access **Service Auth** policy before routing `/chat` and `/chat/negotiate` to the hub. The hub handles synthetic messages and relies on Access for this transport smoke test. Application identity, method authorization, and application revocation require the Runner and Orchestrator integration.

In the workstation session, load `CF_ACCESS_CLIENT_ID` and `CF_ACCESS_CLIENT_SECRET` from secure storage, then start the client.

```sh
dotnet run --project src/Client -- https://runner-pilot.devdalben.com
```

Verify that the client connects, receives a broadcast, and logs an invocation reply. Run the client with both token values unset and then with an invalid token pair. In each case, connection should fail before the hub receives an invocation. With a valid token, restart the server and observe reconnection and a new reply. Record elapsed time and the deployed digest. Use a separate test credential to check how Access revocation affects a new connection and an existing socket.
