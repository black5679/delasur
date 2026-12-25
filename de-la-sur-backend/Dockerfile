# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/DeLaSur.Api/DeLaSur.Api.csproj", "src/DeLaSur.Api/"]
COPY ["src/DeLaSur.Infrastructure/DeLaSur.Infrastructure.csproj", "src/DeLaSur.Infrastructure/"]
COPY ["src/DeLaSur.Application/DeLaSur.Application.csproj", "src/DeLaSur.Application/"]
COPY ["src/DeLaSur.Domain/DeLaSur.Domain.csproj", "src/DeLaSur.Domain/"]
COPY ["src/DeLaSur.SharedKernel/DeLaSur.SharedKernel.csproj", "src/DeLaSur.SharedKernel/"]
COPY ["Directory.Packages.props", "."]
RUN dotnet restore "src/DeLaSur.Api/DeLaSur.Api.csproj"
COPY . .
WORKDIR "/src/src/DeLaSur.Api"
RUN dotnet publish "DeLaSur.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DeLaSur.Api.dll"]
