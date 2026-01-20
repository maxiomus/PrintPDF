using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Spno", "Boxno")]
[Table("NVLT_ScanPack_BoxH")]
[Index("Rowguid", Name = "MSmerge_index_754869806", IsUnique = true)]
public partial class ScanPackBoxH
{
    [Key]
    [Column("spno")]
    public int Spno { get; set; }

    [Key]
    [Column("boxno")]
    public int Boxno { get; set; }

    [Column("sosno")]
    public int Sosno { get; set; }

    [Column("pickno")]
    public int Pickno { get; set; }

    [Column("sono")]
    public int? Sono { get; set; }

    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Customer { get; set; }

    [Column("weight", TypeName = "decimal(18, 0)")]
    public decimal? Weight { get; set; }

    [Column("freight", TypeName = "money")]
    public decimal? Freight { get; set; }

    [Column("id")]
    public int Id { get; set; }

    [Column("UCC128no")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Ucc128no { get; set; }

    [Column("boxtype")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Boxtype { get; set; }

    [Column("trackingNo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TrackingNo { get; set; }

    [Column("declaredValue", TypeName = "money")]
    public decimal? DeclaredValue { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
