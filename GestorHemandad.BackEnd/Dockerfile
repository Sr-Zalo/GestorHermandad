# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiamos la solución y el proyecto
COPY FP.Dual.BackEnd.sln .
COPY FP.Dual.BackEnd/ FP.Dual.BackEnd/

# Restauramos
RUN dotnet restore FP.Dual.BackEnd.sln

# Publicamos
WORKDIR /app/FP.Dual.BackEnd
RUN dotnet publish -c Release -o out

# Etapa runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/FP.Dual.BackEnd/out .

EXPOSE 80
ENTRYPOINT ["dotnet", "FP.Dual.BackEnd.dll"]
