FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HIKToday.Web/HIKToday.Web.csproj HIKToday.Web/
RUN dotnet restore HIKToday.Web/HIKToday.Web.csproj

COPY HIKToday.Web/ HIKToday.Web/
RUN dotnet publish HIKToday.Web/HIKToday.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /data
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HIKToday.Web.dll"]
