FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
ENV ASPNETCORE_HTTP_PORTS=80
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ARG SLB_CA1
RUN echo "${SLB_CA1}" >> /usr/local/share/ca-certificates/slb_ca.crt
RUN chmod 644 /usr/local/share/ca-certificates/slb_ca.crt && update-ca-certificates
ARG NUGET_FEEDS
RUN echo "${NUGET_FEEDS}" >> NuGet.Config
COPY ["Fuse.WebApi/Slb.Prism.RO.Service.Fuse.WebApi.csproj", "Fuse.WebApi/"]
RUN dotnet restore Fuse.WebApi/Slb.Prism.RO.Service.Fuse.WebApi.csproj --configfile NuGet.Config
COPY . .
WORKDIR "/src/Fuse.WebApi"
RUN dotnet build "Slb.Prism.RO.Service.Fuse.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Slb.Prism.RO.Service.Fuse.WebApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Slb.Prism.RO.Service.Fuse.WebApi.dll"]
