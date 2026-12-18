# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Kopieer eerst de csproj's zodat restore gecachet wordt
COPY ["MyMes.WebApp/MyMes.WebApp.csproj", "MyMes.WebApp/"]
COPY ["MyMes.Domain/MyMes.Domain.csproj", "MyMes.Domain/"]
RUN dotnet restore "MyMes.WebApp/MyMes.WebApp.csproj"

# Kopieer de rest en publiceer
COPY . .
RUN dotnet publish "MyMes.WebApp/MyMes.WebApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "MyMes.WebApp.dll"]
