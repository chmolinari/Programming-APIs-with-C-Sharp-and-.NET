# Developing a web Api using ASP.NET Core MVC

This is a training project. The code is not production quality and shouldn't be used in any production environment.

## Database

This project uses a SQL Server database in a Docker container. The connection string is stored in the user secrets, but i'm leaving the connection string used here, for reference.

`"ConnectionStrings:Cars" "Server=localhost,1433;Database=Cars;User Id=sa;Password=P4ssw@rd;TrustServerCertificate=True"`