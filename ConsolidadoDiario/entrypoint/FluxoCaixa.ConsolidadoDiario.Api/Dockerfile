FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj files (exclude tests)
COPY --parents --exclude=**/Tests **/*.csproj ./

RUN dotnet restore ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api/FluxoCaixa.ConsolidadoDiario.Api.csproj

COPY . .

RUN dotnet publish ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api/FluxoCaixa.ConsolidadoDiario.Api.csproj -c Release -o /app/publish -v minimal

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "FluxoCaixa.ConsolidadoDiario.Api.dll"]
