FROM mcr.microsoft.com/dotnet/runtime:7.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["OrderProcessing.Worker/OrderProcessing.Worker.csproj", "OrderProcessing.Worker/"]
COPY ["../OrderProcessing.Core/OrderProcessing.Core.csproj", "OrderProcessing.Core/"]
RUN dotnet restore "OrderProcessing.Worker/OrderProcessing.Worker.csproj"
COPY . .
WORKDIR "/src/OrderProcessing.Worker"
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrderProcessing.Worker.dll"]
