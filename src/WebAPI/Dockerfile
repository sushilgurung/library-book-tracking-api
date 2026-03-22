FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["LibraryBookTracking.sln", "./"]
COPY ["Solution Items/Directory.Build.props", "Solution Items/"]
COPY ["Solution Items/Directory.Packages.props", "Solution Items/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/WebAPI/WebAPI.csproj", "src/WebAPI/"]

RUN dotnet restore "src/WebAPI/WebAPI.csproj"

COPY . .
RUN dotnet publish "src/WebAPI/WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WebAPI.dll"]
