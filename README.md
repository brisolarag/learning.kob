# Sample K8S deployment
This repository is managed to deploy a sample Angular UI and .NET 10 API application using Kubernetes

## .NET 10 reference
##### 1. Build API image
```
docker build -t sample-dotnet-api:latest ./sample-dotnet-api
```
##### 2. Load image at Kind Cluster
```
kind load docker-image sample-dotnet-api:latest
```

## Angular reference
##### 1. Build UI image
```
docker build -t sample-angular-ui:latest ./sample-angular-ui
```

##### 2. Load image at Kind Cluster
```
kind load docker-image sample-angular-ui:latest
```