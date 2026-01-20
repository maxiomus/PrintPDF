using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_SERIALNO")]
public partial class SerialNo
{
    [Key]
    [Column("serialkey")]
    [StringLength(20)]
    [Unicode(false)]
    public string Serialkey { get; set; } = null!;

    [Column("serialno")]
    public int Serialno { get; set; }
}
