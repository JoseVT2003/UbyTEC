# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy and restore dependencies
COPY *.csproj .
RUN dotnet restore

# Copy and build the application
COPY . .
RUN dotnet publish -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copy the built application from the build stage
COPY --from=build /app/out/ .

# Set the URL for the application to listen on ports
ENV ASPNETCORE_URLS="https://+:5001;http://+:5000"

# Set the environment variable
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5001 5000

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=40s --retries=3 \
    CMD curl -f https://localhost:5001/swagger || exit 1

# Run the application
ENTRYPOINT ["dotnet", "UbyApi.dll"]