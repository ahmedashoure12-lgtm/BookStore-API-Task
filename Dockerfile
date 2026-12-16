# syntax=docker/dockerfile:1

# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# نسخ ملف المشروع لوحده الأول عشان طبقة الـ restore تتخزن في الـ cache
COPY BookStore.API/BookStore.API.csproj BookStore.API/
RUN dotnet restore BookStore.API/BookStore.API.csproj

COPY BookStore.API/ BookStore.API/
RUN dotnet publish BookStore.API/BookStore.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# تشغيل بمستخدم غير root (موجود في الـ images الرسمية)
USER $APP_UID

ENV ASPNETCORE_ENVIRONMENT=Production
# الـ images الرسمية بتسمع على 8080 افتراضياً
EXPOSE 8080

ENTRYPOINT ["dotnet", "BookStore.API.dll"]
