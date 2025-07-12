# Multi-stage Dockerfile for Teach language
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copy project files
COPY Teach.fsproj ./
COPY Teach.Tests.fsproj ./
COPY Teach.sln ./

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY src/ ./src/
COPY tests/ ./tests/
COPY examples/ ./examples/

# Build and test
RUN dotnet build --no-restore -c Release
RUN dotnet test --no-build -c Release

# Publish the application
RUN dotnet publish -c Release -o out --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# Install dependencies for running .NET apps
RUN apt-get update && apt-get install -y --no-install-recommends \
    ca-certificates \
    && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=build-env /app/out .

# Copy examples
COPY --from=build-env /app/examples ./examples

# Create a non-root user
RUN groupadd -g 1000 teach && useradd -u 1000 -g teach -s /bin/bash teach
USER teach

# Set entrypoint
ENTRYPOINT ["dotnet", "Teach.dll"]

# Default command shows help
CMD ["--help"]