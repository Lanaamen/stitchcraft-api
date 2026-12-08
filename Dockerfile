# Step 1: build the app with the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the project file first and download the packages
COPY *.csproj ./
RUN dotnet restore

# Copy the rest of the code and build a release version
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Step 2: run the app with the smaller ASP.NET runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# The app listens on port 8080 inside the container
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Stitchcraft.Api.dll"]
