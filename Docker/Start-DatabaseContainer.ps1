$Program = "docker"
[string[]]$Arguments = @(
      "run"
    , "-tid"
    , "-p 1433:1433"
    , "-e", "ACCEPT_EULA=Y"
    , "-e", "MSSQL_PID=Developer"
    , "-e", "MSSQL_SA_PASSWORD=P4ssw@rd"
    , "-e", "MSSQL_AGENT_ENABLED=true"
    , "--name", "aspnet-core-api-database"
    , "--cpus", "2"
    , "--memory", "4g"
    , "aspnet-core-api-database:latest"
 )

Start-Process -FilePath $Program -ArgumentList $Arguments -Wait
