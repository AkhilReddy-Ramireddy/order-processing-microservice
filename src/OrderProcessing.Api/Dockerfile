FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["OrderProcessing.Api/OrderProcessing.Api.csproj", "OrderProcessing.Api/"]
COPY ["../OrderProcessing.Core/OrderProcessing.Core.csproj", "OrderProcessing.Core/"]
RUN dotnet restore "OrderProcessing.Api/OrderProcessing.Api.csproj"
COPY . .
WORKDIR "/src/OrderProcessing.Api"
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrderProcessing.Api.dll"]
