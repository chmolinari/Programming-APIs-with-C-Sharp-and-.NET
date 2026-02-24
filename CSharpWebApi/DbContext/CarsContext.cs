using Microsoft.EntityFrameworkCore;

namespace Model.DbContext;

public partial class CarsContext : Microsoft.EntityFrameworkCore.DbContext
{
    public CarsContext() { }

    public CarsContext(DbContextOptions<CarsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Car> Cars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) { OnModelCreatingPartial(modelBuilder); }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}