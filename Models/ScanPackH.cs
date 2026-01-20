using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_ScanPackH")]
[Index("Rowguid", Name = "MSmerge_index_722869692", IsUnique = true)]
public partial class ScanPackH
{
    [Key]
    [Column("spno")]
    public int Spno { get; set; }

    [Column("sosno")]
    public int Sosno { get; set; }

    [Column("spdate", TypeName = "datetime")]
    public DateTime Spdate { get; set; }

    [Column("pickno")]
    public int Pickno { get; set; }

    [Column("sono")]
    public int? Sono { get; set; }

    [Column("memo")]
    [StringLength(2000)]
    [Unicode(false)]
    public string? Memo { get; set; }

    [Column("houseMemo")]
    [StringLength(2000)]
    [Unicode(false)]
    public string? HouseMemo { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("createUser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CreateUser { get; set; }

    [Column("createDate", TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    [Column("updateUser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UpdateUser { get; set; }

    [Column("updateDate", TypeName = "datetime")]
    public DateTime? UpdateDate { get; set; }

    [Column("numbox")]
    public int? Numbox { get; set; }

    [Column("weight_total", TypeName = "decimal(18, 0)")]
    public decimal? WeightTotal { get; set; }

    [Column("freight_total", TypeName = "money")]
    public decimal? FreightTotal { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("rti")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Rti { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
