use master;
go

create database Cars;
go

use Cars;
go

create table Cars (
    name           varchar(100) not null,
    mpg            decimal(5,1) null,
    cylinders      int          not null,
    displacement   decimal(5,1) not null,
    horsepower     int          null,
    weight         int          not null,
    acceleration   decimal(4,1) not null,
    model_year     int          not null,
    origin         varchar(10)  not null
);
go

bulk insert Cars
from '/tmp/Automobile.csv'
with (
    firstrow     = 2,
    fieldterminator = ',',
    rowterminator   = '\n',
    tablock
);
go
