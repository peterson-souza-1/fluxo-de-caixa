FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY --parents --exclude=**/Tests --exclude=**/Lancamento **/*.csproj ./
RUN ls /src/*

RUN dotnet restore ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Worker/FluxoCaixa.ConsolidadoDiario.Worker.csproj
COPY  . .

RUN dotnet publish ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Worker/FluxoCaixa.ConsolidadoDiario.Worker.csproj -c Release -o /app/publish -v minimal

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "FluxoCaixa.ConsolidadoDiario.Worker.dll"]
