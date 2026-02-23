# Docker - SQL Server Database

SQL Server 2022 container pre-loaded with the Auto MPG dataset (UCI Machine Learning Repository, originally from StatLib at Carnegie Mellon).

## Build and Run

```powershell
# Build the image (from the Docker directory)
./New-DockerImage.ps1

# Run the container
./Start-DatabaseContainer.ps1
```

## Files

| File | Description |
|---|---|
| `Dockerfile` | Builds the SQL Server image with pre-loaded data |
| `CreateDatabase.sql` | Creates the `Cars` database, table, and bulk-imports `Automobile.csv` |
| `Automobile.csv` | 398 car records (model years 1970–1982) |
| `entrypoint.sh` | Init script that starts SQL Server, runs the SQL, then shuts down (used during build) |
| `New-DockerImage.ps1` | Builds and tags the Docker image |
| `Start-DatabaseContainer.ps1` | Starts the container (port 1433, SA password: `P4ssw@rd`) |

## Dataset Columns

| Column | Unit | Notes |
|---|---|---|
| name | — | Make and model |
| mpg | miles per gallon | US fuel economy |
| cylinders | count | — |
| displacement | cubic inches (ci) | US engine size standard of the era |
| horsepower | horsepower (hp) | Brake horsepower (some records have missing values) |
| weight | pounds (lbs) | Curb weight |
| acceleration | seconds | Time from 0 to 60 mph |
| model_year | 2-digit year | 70 = 1970, 82 = 1982 |
| origin | — | usa, japan, or europe |