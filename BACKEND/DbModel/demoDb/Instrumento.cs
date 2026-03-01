using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DbModel.demoDb;

[Table("instrumento")]
[Index("IdTipo", Name = "fk_instrumento_tipo")]
public partial class Instrumento
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_tipo")]
    public int IdTipo { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("modelo")]
    [StringLength(100)]
    public string? Modelo { get; set; }

    [Column("material")]
    [StringLength(100)]
    public string? Material { get; set; }

    [Column("marca")]
    [StringLength(100)]
    public string? Marca { get; set; }

    [Column("precio", TypeName = "decimal(10,2)")]
    public decimal? Precio { get; set; }

    [Column("user_create")]
    public int UserCreate { get; set; }

    [Column("user_update")]
    public int? UserUpdate { get; set; }

    [Column("date_created", TypeName = "timestamp")]
    public DateTime? DateCreated { get; set; }

    [Column("date_update", TypeName = "timestamp")]
    public DateTime? DateUpdate { get; set; }

    [ForeignKey("IdTipo")]
    [InverseProperty("Instrumento")]
    public virtual InstrumentoTipo IdTipoNavigation { get; set; } = null!;
}