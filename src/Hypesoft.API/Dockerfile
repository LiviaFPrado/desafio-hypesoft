# ===== build =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia apenas os csproj para aproveitar cache do restore
COPY Hypesoft.sln ./
COPY src/Hypesoft.Domain/Hypesoft.Domain.csproj src/Hypesoft.Domain/
COPY src/Hypesoft.Application/Hypesoft.Application.csproj src/Hypesoft.Application/
COPY src/Hypesoft.Infrastructure/Hypesoft.Infrastructure.csproj src/Hypesoft.Infrastructure/
COPY src/Hypesoft.API/Hypesoft.API.csproj src/Hypesoft.API/

# 👇 em vez de restaurar a solução (que inclui tests), restaure só a API
RUN dotnet restore src/Hypesoft.API/Hypesoft.API.csproj

# Copia o restante do código
COPY . .

# Publica somente a API
RUN dotnet publish src/Hypesoft.API/Hypesoft.API.csproj -c Release -o /app/publish

# ===== runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
ENTRYPOINT ["dotnet", "Hypesoft.API.dll"]

