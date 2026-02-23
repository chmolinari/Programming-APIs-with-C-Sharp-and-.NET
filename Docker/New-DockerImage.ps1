#!/usr/bin/env pwsh
Start-Process -FilePath docker -ArgumentList "build -t aspnet-core-api-database:1.0.0 ." -NoNewWindow -Wait
Start-Process -FilePath docker -ArgumentList "tag aspnet-core-api-database:1.0.0 aspnet-core-api-database:latest" -NoNewWindow -Wait