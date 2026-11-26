FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json ./
COPY src/BsgOrderBook.Web/BsgOrderBook.Web.csproj src/BsgOrderBook.Web/
RUN dotnet restore src/BsgOrderBook.Web/BsgOrderBook.Web.csproj
COPY . .
RUN dotnet publish src/BsgOrderBook.Web/BsgOrderBook.Web.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out ./
USER app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "BsgOrderBook.Web.dll"]
