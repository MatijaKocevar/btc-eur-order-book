FROM node:26-alpine AS client
WORKDIR /repo/src/BsgOrderBook.Web/ClientApp
COPY src/BsgOrderBook.Web/ClientApp/package*.json ./
RUN npm ci
COPY src/BsgOrderBook.Web/ClientApp/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo
COPY global.json ./
COPY src/BsgOrderBook.Web/BsgOrderBook.Web.csproj src/BsgOrderBook.Web/
RUN dotnet restore src/BsgOrderBook.Web/BsgOrderBook.Web.csproj
COPY . .
COPY --from=client /repo/src/BsgOrderBook.Web/wwwroot ./src/BsgOrderBook.Web/wwwroot
RUN dotnet publish src/BsgOrderBook.Web/BsgOrderBook.Web.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out ./
USER app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "BsgOrderBook.Web.dll"]
