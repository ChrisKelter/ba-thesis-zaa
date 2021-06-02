### docker image with dotnet and nodejs to run unit tests in ci
### build: docker build -t docker.uibk.ac.at:443/csav4726/zaa .
### push : docker push docker.uibk.ac.at:443/csav4726/zaa

# microsoft dotnet as base image
FROM mcr.microsoft.com/dotnet/sdk:5.0-alpine

# install node and openssl
RUN apk add --update nodejs npm openssl
# install chromedriver for selenium tests
RUN apk add chromium chromium-chromedriver

ENV DOTNET_USE_POLLING_FILE_WATCHER=true
