using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model;

[Keyless]
public class Car
{
    [Column("name")]
    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("mpg", TypeName = "decimal(5, 1)")]
    public decimal? Mpg { get; set; }

    [Column("cylinders")] public int Cylinders { get; set; }

    [Column("displacement", TypeName = "decimal(5, 1)")]
    public decimal Displacement { get; set; }

    [Column("horsepower")] public int? Horsepower { get; set; }

    [Column("weight")] public int Weight { get; set; }

    [Column("acceleration", TypeName = "decimal(4, 1)")]
    public decimal Acceleration { get; set; }

    [Column("model_year")] public int ModelYear { get; set; }

    [Column("origin")]
    [StringLength(10)]
    [Unicode(false)]
    public string Origin { get; set; } = null!;
}