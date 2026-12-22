FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Event/Event.csproj", "Event/"]
COPY ["PaymentService/PaymentService.Models/PaymentService.Models.csproj", "PaymentService/PaymentService.Models/"]
COPY ["PaymentService/PaymentService.UseCases/PaymentService.UseCases.csproj", "PaymentService/PaymentService.UseCases/"]
COPY ["PaymentService/PaymentService.Infrastructure/PaymentService.Infrastructure.csproj", "PaymentService/PaymentService.Infrastructure/"]
COPY ["PaymentService/PaymentService.Presentation/PaymentService.Presentation.csproj", "PaymentService/PaymentService.Presentation/"]
COPY ["PaymentService/PaymentService.Host/PaymentService.Host.csproj", "PaymentService/PaymentService.Host/"]

RUN dotnet restore "PaymentService/PaymentService.Host/PaymentService.Host.csproj"

COPY . .
WORKDIR "/src/PaymentService/PaymentService.Host"
RUN dotnet publish "PaymentService.Host.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PaymentService.Host.dll"]