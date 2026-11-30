FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY *.csproj ./
COPY Protos ./Protos
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV GRPC_SERVER_ADDRESS=http://grpc-server:8080
ENTRYPOINT ["dotnet", "GrpcClient.dll"]
