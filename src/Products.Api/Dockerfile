FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json ./
COPY Products.slnx ./
COPY src/Products.Domain/Products.Domain.csproj src/Products.Domain/
COPY src/Products.Application/Products.Application.csproj src/Products.Application/
COPY src/Products.Infrastructure/Products.Infrastructure.csproj src/Products.Infrastructure/
COPY src/Products.Api/Products.Api.csproj src/Products.Api/
COPY tests/Products.UnitTests/Products.UnitTests.csproj tests/Products.UnitTests/
COPY tests/Products.IntegrationTests/Products.IntegrationTests.csproj tests/Products.IntegrationTests/
RUN dotnet restore src/Products.Api/Products.Api.csproj

COPY src/ src/
RUN dotnet publish src/Products.Api/Products.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "Products.Api.dll"]
