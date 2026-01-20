using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("PaymentNo", "ChargeType", "InvoiceNo", "Cmno", "AdjustId")]
[Table("NVLT_paymentD")]
[Index("Rowguid", Name = "MSmerge_index_1794105432", IsUnique = true)]
public partial class PaymentD
{
    [Key]
    [Column("paymentNo")]
    public int PaymentNo { get; set; }

    [Key]
    [Column("invoiceNo")]
    public int InvoiceNo { get; set; }

    [Key]
    [Column("cmno")]
    public int Cmno { get; set; }

    [Column("paymentDate", TypeName = "datetime")]
    public DateTime? PaymentDate { get; set; }

    [Column("paidAmount", TypeName = "money")]
    public decimal? PaidAmount { get; set; }

    [Column("id")]
    public int Id { get; set; }

    [Column("pay_discount", TypeName = "money")]
    public decimal? PayDiscount { get; set; }

    [Column("pay_writeoff", TypeName = "money")]
    public decimal? PayWriteoff { get; set; }

    [Column("pay_credit", TypeName = "money")]
    public decimal? PayCredit { get; set; }

    [Key]
    [Column("charge_type")]
    [StringLength(10)]
    [Unicode(false)]
    public string ChargeType { get; set; } = null!;

    [Key]
    [Column("adjust_id")]
    public int AdjustId { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
