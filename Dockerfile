FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first for better layer caching
COPY ["RestauranteNFcode/RestauranteNFcode.csproj", "RestauranteNFcode/"]
RUN dotnet restore "RestauranteNFcode/RestauranteNFcode.csproj"

# Copy the rest of the source
COPY . .

RUN dotnet publish "RestauranteNFcode/RestauranteNFcode.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Hostinger / containers often prefer 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RestauranteNFcode.dll"]

