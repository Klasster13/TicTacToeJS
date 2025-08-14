FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY TicTacToe/TicTacToe.csproj .
RUN dotnet restore

COPY TicTacToe/. .
RUN dotnet publish -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:6543

EXPOSE 6543

ENTRYPOINT ["dotnet", "TicTacToe.dll"]