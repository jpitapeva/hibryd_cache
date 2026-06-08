FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
USER root
RUN apt-get update -y
RUN apt-get install -y gss-ntlmssp
WORKDIR /src

# Copy everything
COPY src src
COPY shared-settings shared-settings
ENV DOTNET_SYSTEM_NET_HTTP_USESOCKETSHTTPHANDLER=0
WORKDIR /src/src/Caching.WebApi

# Build and publish a release
RUN dotnet restore 
RUN dotnet build -c Release --no-restore
RUN dotnet publish -c Release -o /app --no-restore --no-build
RUN ln -sf /usr/share/zoneinfo/America/Sao_Paulo /etc/localtime

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
RUN useradd -ms /bin/bash default
USER default
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Caching.WebApi.dll"]