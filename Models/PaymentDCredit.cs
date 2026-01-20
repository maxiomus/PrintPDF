using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("PaymentNo", "ChargeType", "InvoiceNo", "Cmno", "AdjustId", "CreditType", "CreditKeyno")]
[Table("NVLT_paymentD_Credit")]
[Index("Rowguid", Name = "MSmerge_index_222011922", IsUnique = true)]
public partial class PaymentDCredit
{
    [Key]
    [Column("paymentNo")]
    public int PaymentNo { get; set; }

    [Key]
    [Column("charge_type")]
    [StringLength(10)]
    [Unicode(false)]
    public string ChargeType { get; set; } = null!;

    [Key]
    [Column("invoiceNo")]
    public int InvoiceNo { get; set; }

    [Key]
    [Column("cmno")]
    public int Cmno { get; set; }

    [Key]
    [Column("adjust_id")]
    public int AdjustId { get; set; }

    [Key]
    [Column("credit_type")]
    [StringLength(10)]
    [Unicode(false)]
    public string CreditType { get; set; } = null!;

    [Key]
    [Column("credit_keyno")]
    public int CreditKeyno { get; set; }

    [Column("applied_Amt", TypeName = "money")]
    public decimal? AppliedAmt { get; set; }

    [Column("id")]
    public int Id { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
