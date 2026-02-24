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

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https: //go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=Cars;User Id=sa;Password=P4ssw@rd;TrustServerCertificate=True"
        );

    protected override void OnModelCreating(ModelBuilder modelBuilder) { OnModelCreatingPartial(modelBuilder); }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}