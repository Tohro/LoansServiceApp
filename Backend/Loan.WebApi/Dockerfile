FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Копируем готовые файлы из артефактов CI
COPY publish/backend/ .

USER $APP_UID
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "Loan.WebApi.dll"]