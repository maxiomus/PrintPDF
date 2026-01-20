using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Spno", "Boxno", "Style", "Color", "Id")]
[Table("NVLT_ScanPack_boxD")]
[Index("Sono", "Style", "Color", Name = "IX_NVLT_ScanPack_boxD")]
[Index("Rowguid", Name = "MSmerge_index_786869920", IsUnique = true)]
public partial class ScanPackBoxD
{
    [Key]
    [Column("spno")]
    public int Spno { get; set; }

    [Key]
    [Column("boxno")]
    public int Boxno { get; set; }

    [Key]
    [Column("style")]
    [StringLength(20)]
    [Unicode(false)]
    public string Style { get; set; } = null!;

    [Key]
    [Column("color")]
    [StringLength(20)]
    [Unicode(false)]
    public string Color { get; set; } = null!;

    [Column("sosno")]
    public int Sosno { get; set; }

    [Column("pickno")]
    public int? Pickno { get; set; }

    [Column("memo")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Memo { get; set; }

    [Column("unit1", TypeName = "decimal(18, 0)")]
    public decimal? Unit1 { get; set; }

    [Column("unit2", TypeName = "decimal(18, 0)")]
    public decimal? Unit2 { get; set; }

    [Column("unit3", TypeName = "decimal(18, 0)")]
    public decimal? Unit3 { get; set; }

    [Column("unit4", TypeName = "decimal(18, 0)")]
    public decimal? Unit4 { get; set; }

    [Column("unit5", TypeName = "decimal(18, 0)")]
    public decimal? Unit5 { get; set; }

    [Column("unit6", TypeName = "decimal(18, 0)")]
    public decimal? Unit6 { get; set; }

    [Column("unit7", TypeName = "decimal(18, 0)")]
    public decimal? Unit7 { get; set; }

    [Column("unit8", TypeName = "decimal(18, 0)")]
    public decimal? Unit8 { get; set; }

    [Column("unit9", TypeName = "decimal(18, 0)")]
    public decimal? Unit9 { get; set; }

    [Column("unit10", TypeName = "decimal(18, 0)")]
    public decimal? Unit10 { get; set; }

    [Column("unit11", TypeName = "decimal(18, 0)")]
    public decimal? Unit11 { get; set; }

    [Column("unit12", TypeName = "decimal(18, 0)")]
    public decimal? Unit12 { get; set; }

    [Column("unit13", TypeName = "decimal(18, 0)")]
    public decimal? Unit13 { get; set; }

    [Column("unit14", TypeName = "decimal(18, 0)")]
    public decimal? Unit14 { get; set; }

    [Column("unit15", TypeName = "decimal(18, 0)")]
    public decimal? Unit15 { get; set; }

    [Column("totalUnit", TypeName = "decimal(18, 0)")]
    public decimal? TotalUnit { get; set; }

    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("sono")]
    public int? Sono { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
