FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Копируем готовые файлы ИЗ CI (не собираем!)
COPY publish/ .

# Настройки из оригинального base
USER $APP_UID
EXPOSE 5000
EXPOSE 5001
ENV ASPNETCORE_URLS=http://+:5000

ENTRYPOINT ["dotnet", "Loan.WebApi.dll"]