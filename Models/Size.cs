using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_size")]
[Index("Rowguid", Name = "MSmerge_index_261575970", IsUnique = true)]
public partial class Size
{
    public Size()
    {
        this.StyleColors = new HashSet<StyleColor>();
    }

    [Key]
    [Column("code")]
    [StringLength(20)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [Column("size1")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size1 { get; set; }

    [Column("size2")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size2 { get; set; }

    [Column("size3")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size3 { get; set; }

    [Column("size4")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size4 { get; set; }

    [Column("size5")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size5 { get; set; }

    [Column("size6")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size6 { get; set; }

    [Column("size7")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size7 { get; set; }

    [Column("size8")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size8 { get; set; }

    [Column("size9")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size9 { get; set; }

    [Column("size10")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size10 { get; set; }

    [Column("size11")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size11 { get; set; }

    [Column("size12")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size12 { get; set; }

    [Column("size13")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size13 { get; set; }

    [Column("size14")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size14 { get; set; }

    [Column("size15")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size15 { get; set; }

    [Column("size16")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size16 { get; set; }

    [Column("size17")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size17 { get; set; }

    [Column("size18")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size18 { get; set; }

    [Column("size19")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size19 { get; set; }

    [Column("size20")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size20 { get; set; }

    [Column("size21")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size21 { get; set; }

    [Column("size22")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size22 { get; set; }

    [Column("size23")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size23 { get; set; }

    [Column("size24")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size24 { get; set; }

    [Column("size25")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size25 { get; set; }

    [Column("size26")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size26 { get; set; }

    [Column("size27")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size27 { get; set; }

    [Column("size28")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size28 { get; set; }

    [Column("size29")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size29 { get; set; }

    [Column("size30")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Size30 { get; set; }

    [Column("nrf1")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf1 { get; set; }

    [Column("nrf2")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf2 { get; set; }

    [Column("nrf3")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf3 { get; set; }

    [Column("nrf4")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf4 { get; set; }

    [Column("nrf5")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf5 { get; set; }

    [Column("nrf6")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf6 { get; set; }

    [Column("nrf7")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf7 { get; set; }

    [Column("nrf8")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf8 { get; set; }

    [Column("nrf9")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf9 { get; set; }

    [Column("nrf10")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf10 { get; set; }

    [Column("nrf11")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf11 { get; set; }

    [Column("nrf12")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf12 { get; set; }

    [Column("nrf13")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf13 { get; set; }

    [Column("nrf14")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf14 { get; set; }

    [Column("nrf15")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Nrf15 { get; set; }

    [Column("sizeCount")]
    public int? SizeCount { get; set; }

    [Column("sample_size")]
    [StringLength(10)]
    [Unicode(false)]
    public string? SampleSize { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }

    //[ForeignKey("SizeCode")]
    //[InverseProperty("SizeCode")]
    public virtual ICollection<StyleColor> StyleColors { get; set; }
}
