FROM mcr.microsoft.com/dotnet/sdk:10.0-resolute AS build
WORKDIR /src
COPY AppLogic/AppLogic.csproj AppLogic/
COPY DataAccess/DataAccess.csproj DataAccess/
COPY Domain/Domain.csproj Domain/
COPY WebApi/WebApi.csproj WebApi/
RUN dotnet restore WebApi/WebApi.csproj
COPY . .
RUN dotnet publish WebApi/WebApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-resolute-chiseled-extra
WORKDIR /app
COPY --from=build /app/publish . 
EXPOSE 8080 
ENTRYPOINT ["dotnet", "WebApi.dll"]