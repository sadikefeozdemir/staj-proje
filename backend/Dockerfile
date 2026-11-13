# 1. Aşama: Build (Derleme)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Proje dosyalarını kopyala
COPY ["EgitimPortali.API/EgitimPortali.API.csproj", "EgitimPortali.API/"]
COPY ["EgitimPortali.Core/EgitimPortali.Core.csproj", "EgitimPortali.Core/"]

# Bağımlılıkları yükle
RUN dotnet restore "EgitimPortali.API/EgitimPortali.API.csproj"

# Tüm kodları kopyala ve yayınla
COPY . .
WORKDIR "/src/EgitimPortali.API"
RUN dotnet publish "EgitimPortali.API.csproj" -c Release -o /app/publish /p:UseAppHost=false
docker build -t egitimportali-api .
# 2. Aşama: Run (Çalıştırma)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Derlenen dosyaları al
COPY --from=build /app/publish .

# Uygulamayı başlat
ENTRYPOINT ["dotnet", "EgitimPortali.API.dll"]