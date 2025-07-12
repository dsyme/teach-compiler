# Teach Language - Docker Image
# Multi-stage build for efficient container image

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build

WORKDIR /src

# Copy project files
COPY Teach.fsproj ./
COPY Teach.Tests.fsproj ./
COPY Teach.sln ./

# Restore dependencies
RUN dotnet restore Teach.sln

# Copy source code
COPY src/ ./src/
COPY tests/ ./tests/
COPY examples/ ./examples/

# Build and test
RUN dotnet build -c Release --no-restore
RUN dotnet test --no-build --verbosity normal -c Release

# Publish the application
RUN dotnet publish Teach.fsproj -c Release -o /app/publish --no-restore --self-contained false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0-alpine AS runtime

# Install dependencies for a complete environment
RUN apk add --no-cache \
    curl \
    bash \
    ca-certificates

# Create a non-root user
RUN addgroup -g 1000 teach && \
    adduser -D -s /bin/bash -u 1000 -G teach teach

WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Copy examples and documentation
COPY --from=build /src/examples ./examples
COPY --from=build /src/README.md ./
COPY --from=build /src/SPECIFICATION.md ./

# Change ownership to teach user
RUN chown -R teach:teach /app

# Switch to non-root user
USER teach

# Create volume for user programs
VOLUME ["/workspace"]

# Set environment variables
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1

# Default command
ENTRYPOINT ["dotnet", "Teach.dll"]
CMD ["--help"]

# Metadata
LABEL maintainer="Teach Language Project" \
      version="1.0.0" \
      description="Teach programming language interpreter" \
      org.opencontainers.image.source="https://github.com/githubnext/dsyme-swarm2"