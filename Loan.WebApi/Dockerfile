FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY ["Loan.WebApi/Loan.WebApi.csproj", "Loan.WebApi/"]
COPY /Loan.Domain.DependencyInjection/Loan.Domain.DependencyInjection.csproj Loan.Domain.DependencyInjection/
COPY /Loan.Storage.DependencyInjection/Loan.Storage.DependencyInjection.csproj Loan.Storage.DependencyInjection/
COPY /Contract.Models/Contract.Models.csproj Contract.Models/ 
COPY /Loan.Domain/Loan.Domain.csproj Loan.Domain/
COPY /Loan.Storage/Loan.Storage.csproj Loan.Storage/

RUN dotnet restore "Loan.WebApi/Loan.WebApi.csproj"
COPY . .

WORKDIR "/src/Loan.WebApi"
RUN dotnet build "Loan.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Loan.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "Loan.WebApi.dll"]
