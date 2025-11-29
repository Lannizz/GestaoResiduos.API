# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["GestaoResiduos.API.csproj", "./"]
RUN dotnet restore "GestaoResiduos.API.csproj"

# Copy source and build
COPY . .
RUN dotnet build "GestaoResiduos.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "GestaoResiduos.API.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 80 443

# Environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80

# Run
ENTRYPOINT ["dotnet", "GestaoResiduos.API.dll"]
