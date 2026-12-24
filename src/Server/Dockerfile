FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Restaura só com os arquivos de projeto, para reaproveitar a camada quando muda apenas o código.
COPY global.json Directory.Build.props ./
COPY src/Server/SignalRTest.Server.csproj src/Server/
RUN dotnet restore src/Server/SignalRTest.Server.csproj
COPY src/Server/ src/Server/

FROM build AS publish
# Commit de origem da imagem; /health/ready o informa.
ARG GIT_COMMIT=local
RUN dotnet publish src/Server/SignalRTest.Server.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false \
    /p:SourceRevisionId=$GIT_COMMIT

FROM base AS final
ARG GIT_COMMIT=local
LABEL org.opencontainers.image.revision=$GIT_COMMIT
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
# Usuário sem root que já vem nas imagens .NET.
USER $APP_UID
ENTRYPOINT ["dotnet", "SignalRTest.Server.dll"]
