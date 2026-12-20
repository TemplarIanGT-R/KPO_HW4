FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Event/Event.csproj", "Event/"]
COPY ["OrdersService/OrdersService.Models/OrdersService.Models.csproj", "OrdersService/OrdersService.Models/"]
COPY ["OrdersService/OrdersService.UseCases/OrdersService.UseCases.csproj", "OrdersService/OrdersService.UseCases/"]
COPY ["OrdersService/OrdersService.Infrastructure/OrdersService.Infrastructure.csproj", "OrdersService/OrdersService.Infrastructure/"]
COPY ["OrdersService/OrdersService.Presentation/OrdersService.Presentation.csproj", "OrdersService/OrdersService.Presentation/"]
COPY ["OrdersService/OrdersService.Host/OrdersService.Host.csproj", "OrdersService/OrdersService.Host/"]

RUN dotnet restore "OrdersService/OrdersService.Host/OrdersService.Host.csproj"

COPY . .
WORKDIR "/src/OrdersService/OrdersService.Host"
RUN dotnet publish "OrdersService.Host.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrdersService.Host.dll"]