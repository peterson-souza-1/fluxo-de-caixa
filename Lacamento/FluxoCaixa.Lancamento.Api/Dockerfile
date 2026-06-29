FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY --parents --exclude=**/Tests --exclude=**/ConsolidadoDiario  **/*.csproj ./


RUN dotnet restore "Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj"
COPY . .
RUN dotnet publish "Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "FluxoCaixa.Lancamento.Api.dll"]
