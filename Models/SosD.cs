using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_SOSD")]
[Index("Rowguid", Name = "MSmerge_index_1477580302", IsUnique = true)]
public partial class SosD
{
    [Column("orderNO")]
    public int OrderNo { get; set; }

    [Column("line")]
    public short? Line { get; set; }

    [Column("style")]
    [StringLength(20)]
    [Unicode(false)]
    public string Style { get; set; } = null!;

    [Column("color")]
    [StringLength(20)]
    [Unicode(false)]
    public string Color { get; set; } = null!;

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("cancelDate", TypeName = "datetime")]
    public DateTime? CancelDate { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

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

    [Column("unit1", TypeName = "decimal(38, 2)")]
    public decimal? Unit1 { get; set; }

    [Column("unit2", TypeName = "decimal(38, 2)")]
    public decimal? Unit2 { get; set; }

    [Column("unit3", TypeName = "decimal(38, 2)")]
    public decimal? Unit3 { get; set; }

    [Column("unit4", TypeName = "decimal(38, 2)")]
    public decimal? Unit4 { get; set; }

    [Column("unit5", TypeName = "decimal(38, 2)")]
    public decimal? Unit5 { get; set; }

    [Column("unit6", TypeName = "decimal(38, 2)")]
    public decimal? Unit6 { get; set; }

    [Column("unit7", TypeName = "decimal(38, 2)")]
    public decimal? Unit7 { get; set; }

    [Column("unit8", TypeName = "decimal(38, 2)")]
    public decimal? Unit8 { get; set; }

    [Column("unit9", TypeName = "decimal(38, 2)")]
    public decimal? Unit9 { get; set; }

    [Column("unit10", TypeName = "decimal(38, 2)")]
    public decimal? Unit10 { get; set; }

    [Column("unit11", TypeName = "decimal(38, 2)")]
    public decimal? Unit11 { get; set; }

    [Column("unit12", TypeName = "decimal(38, 2)")]
    public decimal? Unit12 { get; set; }

    [Column("unit13", TypeName = "decimal(38, 2)")]
    public decimal? Unit13 { get; set; }

    [Column("unit14", TypeName = "decimal(38, 2)")]
    public decimal? Unit14 { get; set; }

    [Column("unit15", TypeName = "decimal(38, 2)")]
    public decimal? Unit15 { get; set; }

    [Column("unit16", TypeName = "decimal(38, 2)")]
    public decimal? Unit16 { get; set; }

    [Column("unit17", TypeName = "decimal(38, 2)")]
    public decimal? Unit17 { get; set; }

    [Column("unit18", TypeName = "decimal(38, 2)")]
    public decimal? Unit18 { get; set; }

    [Column("unit19", TypeName = "decimal(38, 2)")]
    public decimal? Unit19 { get; set; }

    [Column("unit20", TypeName = "decimal(38, 2)")]
    public decimal? Unit20 { get; set; }

    [Column("unit21", TypeName = "decimal(38, 2)")]
    public decimal? Unit21 { get; set; }

    [Column("unit22", TypeName = "decimal(38, 2)")]
    public decimal? Unit22 { get; set; }

    [Column("unit23", TypeName = "decimal(38, 2)")]
    public decimal? Unit23 { get; set; }

    [Column("unit24", TypeName = "decimal(38, 2)")]
    public decimal? Unit24 { get; set; }

    [Column("unit25", TypeName = "decimal(38, 2)")]
    public decimal? Unit25 { get; set; }

    [Column("unit26", TypeName = "decimal(38, 2)")]
    public decimal? Unit26 { get; set; }

    [Column("unit27", TypeName = "decimal(38, 2)")]
    public decimal? Unit27 { get; set; }

    [Column("unit28", TypeName = "decimal(38, 2)")]
    public decimal? Unit28 { get; set; }

    [Column("unit29", TypeName = "decimal(38, 2)")]
    public decimal? Unit29 { get; set; }

    [Column("unit30", TypeName = "decimal(38, 2)")]
    public decimal? Unit30 { get; set; }

    [Column("totalUnit", TypeName = "decimal(38, 2)")]
    public decimal? TotalUnit { get; set; }

    [Column("price", TypeName = "money")]
    public decimal? Price { get; set; }

    [Column("extPrice", TypeName = "decimal(38, 6)")]
    public decimal? ExtPrice { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    public string? Memo { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [Column("cancelReason")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CancelReason { get; set; }

    [Column("season")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Season { get; set; }

    [Column("promotion")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Promotion { get; set; }

    [Column("invoiceNO")]
    public int? InvoiceNo { get; set; }

    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("sosno")]
    public int? Sosno { get; set; }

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

    [Column("po_receive_no")]
    public short? PoReceiveNo { get; set; }

    [Column("pono")]
    public short? Pono { get; set; }

    [Column("sodid")]
    public int? Sodid { get; set; }

    [Column("inventoryid")]
    public int? Inventoryid { get; set; }

    [Column("pickno")]
    public int? Pickno { get; set; }

    [Column("spno")]
    public int? Spno { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
