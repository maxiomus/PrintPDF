using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Customer", "Po", "Pickno", "Prepackno")]
[Table("NVLT_PICK_PREPACK")]
[Index("Rowguid", Name = "MSmerge_index_953158541", IsUnique = true)]
public partial class PickPrepack
{
    [Key]
    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string Customer { get; set; } = null!;

    [Key]
    [Column("po")]
    [StringLength(20)]
    [Unicode(false)]
    public string Po { get; set; } = null!;

    [Key]
    [Column("pickno")]
    public int Pickno { get; set; }

    [Key]
    [Column("prepackno")]
    [StringLength(100)]
    [Unicode(false)]
    public string Prepackno { get; set; } = null!;

    [Column("qty")]
    public int? Qty { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
