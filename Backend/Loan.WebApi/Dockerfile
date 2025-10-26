FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY ["Backend/Loan.WebApi/Loan.WebApi.csproj", "Backend/Loan.WebApi/"]
COPY Backend/Loan.Domain.DependencyInjection/Loan.Domain.DependencyInjection.csproj Backend/Loan.Domain.DependencyInjection/
COPY Backend/Loan.Storage.DependencyInjection/Loan.Storage.DependencyInjection.csproj Backend/Loan.Storage.DependencyInjection/
COPY Backend/Contract.Models/Contract.Models.csproj Backend/Contract.Models/ 
COPY Backend/Loan.Domain/Loan.Domain.csproj Backend/Loan.Domain/
COPY Backend/Loan.Storage/Loan.Storage.csproj Backend/Loan.Storage/

RUN dotnet restore "Backend/Loan.WebApi/Loan.WebApi.csproj"
COPY . .

WORKDIR "/src/Backend/Loan.WebApi"
RUN dotnet build "Loan.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Loan.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "Loan.WebApi.dll"]
