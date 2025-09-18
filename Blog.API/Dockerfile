
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


COPY ["Blog.API/Blog.API.csproj", "Blog.API/"]
COPY ["Blog.Application/Blog.Application.csproj", "Blog.Application/"]
COPY ["Blog.Domain/Blog.Domain.csproj", "Blog.Domain/"]
COPY ["Blog.Infrastructure/Blog.Infrastructure.csproj", "Blog.Infrastructure/"]


RUN dotnet restore "Blog.API/Blog.API.csproj"


COPY . .


WORKDIR "/src/Blog.API"
RUN dotnet build "Blog.API.csproj" -c Release -o /app/build


FROM build AS publish
RUN dotnet publish "Blog.API.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .


COPY --from=build /app/build/Blog.API.dll .
COPY --from=build /app/build/Blog.Infrastructure.dll .
COPY --from=build /app/build/Blog.Domain.dll .
COPY --from=build /app/build/Blog.Application.dll .

ENTRYPOINT ["dotnet", "Blog.API.dll"]