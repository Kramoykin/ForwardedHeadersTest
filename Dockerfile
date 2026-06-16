FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ForwardedHeadersTest.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish ForwardedHeadersTest.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:5055
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5055

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "ForwardedHeadersTest.dll"]
