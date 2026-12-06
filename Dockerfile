FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["KindergartenApi.csproj", "./"]
RUN dotnet restore "KindergartenApi.csproj"
COPY . .
RUN dotnet publish "KindergartenApi.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "KindergartenApi.dll"]
