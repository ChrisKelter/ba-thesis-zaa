### docker image with dotnet and nodejs to run unit tests in ci
### build: docker build -t docker.uibk.ac.at:443/csav4726/zaa .
### push : docker push docker.uibk.ac.at:443/csav4726/zaa

# microsoft dotnet as base image
FROM mcr.microsoft.com/dotnet/sdk:5.0-alpine

# install node and openssl
RUN apk add --update nodejs
RUN apk add --update npm 
RUN apk add --update openssl

# increase file watcher limit
RUN echo fs.inotify.max_user_watches=8192 | tee -a /etc/sysctl.conf && sysctl -p
