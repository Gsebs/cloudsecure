# Multi-stage Dockerfile so that it is smaller and safer 
#one image to build the app with the compilers and tools 
#then copies finals outputs to a final smaller image that only runs the app


#STAGE 1: Base Runtime 

#start with this premade image (mcr.microsoft.com/dotnet/aspnet:8.0)
# (mcr.microsoft.com/dotnet/aspnet:8.0) which is Microsofts .NET 8 runtime image for running ASP.NET apps
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
#container is listening on port 8080
EXPOSE 8080

#STAGE 2: Build Enviornment 

#New stage based on the SDK .NET 8 image (SDK includes the tools and compilers)
#.NET 8 SDK is huge (800mb) image because it contains all the compilers and tools, so we only use to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
#copy the ApiGateway.csproj file into the container /src folder 
COPY ["ApiGateway.csproj", "./"]
#install all dependencies (downloads all caches and NuGet packages) the projct needs
RUN dotnet restore "ApiGateway.csproj"
#Copy everything else from project folder into the /src folder in the container 
COPY . .
#dotnet build is where we compile the C# code then we place the build output in the /app/build folder
RUN dotnet build "ApiGateway.csproj" -c Release -o /app/build


#STAGE 3: Publishing 

FROM build AS publish
#dotnet publish produces the final runnable output for deployment 
RUN dotnet publish "ApiGateway.csproj" -c Release -o /app/publish


#STAGE 4: Final Production Image


#we use the base .NET ASPNET as a runtime only image since it is smaller and only contains what is nesscary to run the pre-compiled app
FROM base as final
WORKDIR /app
#copy the final published files from the publish stage and copy it into our current dir
COPY --from=publish /app/publish .
#when the container starts run: dotnet ApiGateway.dll (the compiled script)
ENTRYPOINT ["dotnet","ApiGateway.dll"]


