# --- ÉTAPE 1 : Build ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# On ajoute "src/" devant les chemins car c'est là qu'ils se trouvent sur ton disque
COPY ["src/PowerplantPlan.Api/PowerplantPlan.Api.csproj", "PowerplantPlan.Api/"]
COPY ["src/PowerplantPlan.Application/PowerplantPlan.Application.csproj", "PowerplantPlan.Application/"]
COPY ["src/PowerplantPlan.Domain/PowerplantPlan.Domain.csproj", "PowerplantPlan.Domain/"]

# Restauration des dépendances
RUN dotnet restore "PowerplantPlan.Api/PowerplantPlan.Api.csproj"

# Copie de tout le code source
COPY . .

# On compile l'API (le chemin final après le COPY est /app/src/...)
WORKDIR "/app/src/PowerplantPlan.Api"
RUN dotnet publish "PowerplantPlan.Api.csproj" -c Release -o /publish

# --- ÉTAPE 2 : Runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "PowerplantPlan.Api.dll"]
