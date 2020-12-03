### docker image with dotnet and nodejs to run unit tests in ci
### build: docker build -t docker.uibk.ac.at:443/csav4726/zaa .
### push : docker push docker.uibk.ac.at:443/csav4726/zaa

FROM mcr.microsoft.com/dotnet/sdk:5.0

# install latest node 15
RUN curl -sL https://deb.nodesource.com/setup_15.x | bash - && apt-get install -y nodejs

