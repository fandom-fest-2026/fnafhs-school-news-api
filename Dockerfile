FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY global.json Directory.Build.props ./
COPY src/FnafhsSchoolNews.Domain/FnafhsSchoolNews.Domain.csproj src/FnafhsSchoolNews.Domain/
COPY src/FnafhsSchoolNews.Application/FnafhsSchoolNews.Application.csproj src/FnafhsSchoolNews.Application/
COPY src/FnafhsSchoolNews.Infrastructure/FnafhsSchoolNews.Infrastructure.csproj src/FnafhsSchoolNews.Infrastructure/
COPY src/FnafhsSchoolNews.Api/FnafhsSchoolNews.Api.csproj src/FnafhsSchoolNews.Api/
RUN dotnet restore src/FnafhsSchoolNews.Api/FnafhsSchoolNews.Api.csproj
COPY src/ src/
RUN dotnet publish src/FnafhsSchoolNews.Api/FnafhsSchoolNews.Api.csproj --no-restore --configuration Release --output /publish -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /publish/ ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "FnafhsSchoolNews.Api.dll"]
