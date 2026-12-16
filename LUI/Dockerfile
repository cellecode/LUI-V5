# =====================================================================
# Etapa 1: compila o Angular (front/) e gera dist/lui-angular/browser
# =====================================================================
FROM node:22-alpine AS front
WORKDIR /front

# Copia so o package.json primeiro para aproveitar o cache do npm
COPY front/package*.json ./
RUN npm ci

COPY front/ ./
RUN npm run build

# =====================================================================
# Etapa 2: compila a API e coloca o Angular dentro de wwwroot
# =====================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia so o .csproj primeiro para aproveitar o cache do restore
COPY LUI.API/LUI.API.csproj LUI.API/
RUN dotnet restore LUI.API/LUI.API.csproj

COPY LUI.API/ LUI.API/
COPY --from=front /front/dist/lui-angular/browser/ LUI.API/wwwroot/
RUN dotnet publish LUI.API/LUI.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# =====================================================================
# Etapa 3: imagem final, pequena, so com o necessario para rodar
# =====================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["dotnet", "LUI.API.dll"]
