using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Pickno", "Style", "Color", "Id")]
[Table("NVLT_pickD")]
[Index("Rowguid", Name = "MSmerge_index_1970106059", IsUnique = true)]
public partial class PickD
{
    [Key]
    [Column("pickno")]
    public int Pickno { get; set; }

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

    [Column("bundle")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Bundle { get; set; }

    [Column("pcsPerBundle")]
    public short? PcsPerBundle { get; set; }

    [Column("bundlePerBox")]
    public short? BundlePerBox { get; set; }

    [Column("pcsPerBox")]
    public short? PcsPerBox { get; set; }

    [Column("numBox")]
    public int? NumBox { get; set; }

    [Column("memo")]
    [StringLength(4000)]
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

    [Column("price", TypeName = "money")]
    public decimal? Price { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("sono")]
    public int Sono { get; set; }

    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("bun1")]
    public short? Bun1 { get; set; }

    [Column("bun2")]
    public short? Bun2 { get; set; }

    [Column("bun3")]
    public short? Bun3 { get; set; }

    [Column("bun4")]
    public short? Bun4 { get; set; }

    [Column("bun5")]
    public short? Bun5 { get; set; }

    [Column("bun6")]
    public short? Bun6 { get; set; }

    [Column("bun7")]
    public short? Bun7 { get; set; }

    [Column("bun8")]
    public short? Bun8 { get; set; }

    [Column("bun9")]
    public short? Bun9 { get; set; }

    [Column("bun10")]
    public short? Bun10 { get; set; }

    [Column("bun11")]
    public short? Bun11 { get; set; }

    [Column("bun12")]
    public short? Bun12 { get; set; }

    [Column("bun13")]
    public short? Bun13 { get; set; }

    [Column("bun14")]
    public short? Bun14 { get; set; }

    [Column("bun15")]
    public short? Bun15 { get; set; }

    [Column("sodid")]
    public int? Sodid { get; set; }

    [Column("allocno")]
    public int? Allocno { get; set; }

    [Column("line")]
    public int? Line { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("systemupdate")]
    public byte? Systemupdate { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }

    //[ForeignKey("PickH")]
    //[InverseProperty("PickH")]
    public virtual PickH? PickH { get; set; }
}
