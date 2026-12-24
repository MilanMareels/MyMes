# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Kopieer eerst de csproj's zodat restore gecachet wordt
COPY ["MyMes.BackgroundServices/MyMesBackground.Services.csproj", "MyMes.BackgroundServices/"]
COPY ["MyMes.Infrastructure/MyMes.Infrastructure.csproj", "MyMes.Infrastructure/"]
COPY ["MyMes.Domain/MyMes.Domain.csproj", "MyMes.Domain/"]
RUN dotnet restore "MyMes.BackgroundServices/MyMesBackground.Services.csproj"

# Kopieer de rest en publiceer
COPY . .
RUN dotnet publish "MyMes.BackgroundServices/MyMesBackground.Services.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyMesBackground.Services.dll"]
