# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY . .
RUN dotnet restore Subscription.ConsoleApp/Subscription.ConsoleApp.csproj
RUN dotnet publish Subscription.ConsoleApp/Subscription.ConsoleApp.csproj -c Release -o out

# Stage 2: runtime
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "Subscription.ConsoleApp.dll"]
