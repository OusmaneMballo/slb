FROM mcr.microsoft.com/dotnet/aspnet:6.0-alpine AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
ARG SLB_CA1
RUN echo "${SLB_CA1}" >> /usr/local/share/ca-certificates/slb_ca.crt
RUN chmod 644 /usr/local/share/ca-certificates/slb_ca.crt && update-ca-certificates
ARG NUGET_FEEDS
RUN echo "${NUGET_FEEDS}" >> NuGet.Config
COPY ["AppStore.WebApi/Slb.Prism.RO.Service.AppStore.WebApi.csproj", "AppStore.WebApi/"]
RUN dotnet restore AppStore.WebApi/Slb.Prism.RO.Service.AppStore.WebApi.csproj --configfile NuGet.Config
COPY . .
WORKDIR "/src/AppStore.WebApi"
RUN dotnet build "Slb.Prism.RO.Service.AppStore.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Slb.Prism.RO.Service.AppStore.WebApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Slb.Prism.RO.Service.AppStore.WebApi.dll"]
