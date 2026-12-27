FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files for layer caching
COPY ["BuildingBlocks/MyWatchMarketplace.SharedKernel/MyWatchMarketplace.SharedKernel.csproj", "BuildingBlocks/MyWatchMarketplace.SharedKernel/"]
COPY ["services/MarketingAgent/MyWatchMarketplace.MarketingAgent.Api/MyWatchMarketplace.MarketingAgent.Api.csproj", "services/MarketingAgent/MyWatchMarketplace.MarketingAgent.Api/"]

# Restore dependencies
RUN dotnet restore "services/MarketingAgent/MyWatchMarketplace.MarketingAgent.Api/MyWatchMarketplace.MarketingAgent.Api.csproj"

# Copy source code and build
COPY BuildingBlocks/ BuildingBlocks/
COPY services/MarketingAgent/ services/MarketingAgent/
WORKDIR "/src/services/MarketingAgent/MyWatchMarketplace.MarketingAgent.Api"
RUN dotnet publish "MyWatchMarketplace.MarketingAgent.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyWatchMarketplace.MarketingAgent.Api.dll"]
