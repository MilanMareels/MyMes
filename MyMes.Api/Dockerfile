# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Kopieer eerst de csproj's zodat restore gecachet wordt
COPY ["MyMes.Api/MyMes.Api.csproj", "MyMes.Api/"]
COPY ["MyMes.Core/MyMes.Core.csproj", "MyMes.Core/"]
COPY ["MyMes.Infrastructure/MyMes.Infrastructure.csproj", "MyMes.Infrastructure/"]
COPY ["MyMes.Domain/MyMes.Domain.csproj", "MyMes.Domain/"]
RUN dotnet restore "MyMes.Api/MyMes.Api.csproj"

# Kopieer de rest en publiceer
COPY . .
RUN dotnet publish "MyMes.Api/MyMes.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "MyMes.Api.dll"]
