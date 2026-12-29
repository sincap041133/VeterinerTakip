# 1. AŞAMA: Uygulamayı çalıştıracak hafif ortam (sadece runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# 2. AŞAMA: Kaynak kodu derleyip yayınlama ortamı (SDK gerekir)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["VeterinerTakip.Api.csproj", "./"]
RUN dotnet restore "./VeterinerTakip.Api.csproj"
COPY . .
RUN dotnet build "./VeterinerTakip.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "./VeterinerTakip.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 3. AŞAMA: Derlenmiş DLL'leri alıp dışarıya açma
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VeterinerTakip.Api.dll"]