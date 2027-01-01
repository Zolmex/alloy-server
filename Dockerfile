# Both servers, compose.yaml chooses which one each container runs

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src/alloy-server
COPY . .
# The server uses the client's XMLs. "client" is the other repository, see compose.yaml
COPY --from=client AlloyClient/Content/Xmls /src/AlloyClient/AlloyClient/Content/Xmls
# AnyCPU, so it also works on ARM
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish AccountServer/AccountServer.csproj -c Release -o /app -p:PlatformTarget=AnyCPU && \
    dotnet publish GameServer/GameServer.csproj -c Release -o /app -p:PlatformTarget=AnyCPU
# The settings in the repository are for development, these are the ones that have to change inside of a container
RUN cd /app/Resources/Config/Data && \
    sed -i 's|<Address>.*</Address>|<Address>*</Address>|' appEngineConfig.xml && \
    sed -i 's|<BehaviorsDir>.*</BehaviorsDir>|<BehaviorsDir>Behaviors</BehaviorsDir>|' gameServerConfig.xml && \
    sed -i 's|<DbFile>.*</DbFile>|<DbFile>data/alloy.db</DbFile>|' databaseConfig.xml && \
    grep -q '<Address>\*</Address>' appEngineConfig.xml && \
    grep -q '<BehaviorsDir>Behaviors<' gameServerConfig.xml && \
    grep -q '<DbFile>data/alloy.db<' databaseConfig.xml

FROM mcr.microsoft.com/dotnet/runtime:10.0
LABEL project=alloy-server
WORKDIR /app
COPY --from=build /app .
RUN mkdir data logs && chown "$APP_UID" data logs
USER $APP_UID
