using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_paymentCode")]
[Index("Rowguid", Name = "MSmerge_index_939150391", IsUnique = true)]
public partial class PaymentCode
{
    [Key]
    [Column("code")]
    [StringLength(20)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [Column("descript")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Descript { get; set; }

    [Column("def")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Def { get; set; }

    [Column("memocode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Memocode { get; set; }

    [Column("pomemocode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Pomemocode { get; set; }

    [Column("invmemocode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Invmemocode { get; set; }

    [Column("ramemocode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Ramemocode { get; set; }

    [Column("factor")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Factor { get; set; }

    [Column("cmmemocode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Cmmemocode { get; set; }

    [Column("account")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Account { get; set; }

    [Column("cod")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Cod { get; set; }

    [Column("creditcard")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Creditcard { get; set; }

    [Column("addMisPercent")]
    public byte? AddMisPercent { get; set; }

    [Column("codmo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Codmo { get; set; }

    [Column("def_FG")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DefFg { get; set; }

    [Column("def_LAS")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DefLas { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
