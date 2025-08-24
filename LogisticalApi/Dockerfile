#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# --- Install native dependencies required by libwkhtmltox ---
RUN apt-get update && apt-get install -y \
    libx11-dev \
    libxext6 \
    libxrender1 \
    libfontconfig1 \
    libjpeg62-turbo \
    libpng16-16 \
    libssl1.1 \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["LogisticalApi/LogisticalApi.csproj", "LogisticalApi/"]
RUN dotnet restore "LogisticalApi/LogisticalApi.csproj"
COPY . .
COPY appsettings.json /src/LogisticalApi/
COPY ./Pemfile/global-bundle.pem /src/LogisticalApi/Pemfile/
WORKDIR "/src/LogisticalApi"
RUN dotnet build "LogisticalApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LogisticalApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app

# Copy the wkhtmltox library from the build stage
COPY --from=build /src/LogisticalApi/Libraries/DinkToPdfLibs/libwkhtmltox.so ./libwkhtmltox.so

COPY --from=build /src/LogisticalApi/Pemfile/global-bundle.pem ./
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LogisticalApi.dll"]