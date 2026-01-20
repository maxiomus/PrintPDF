using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Keyless]
[Table("NVLT_paymentD_Credit_BACK")]
public partial class PaymentDCreditBack
{
    [Column("paymentNo")]
    public int PaymentNo { get; set; }

    [Column("charge_type")]
    [StringLength(10)]
    [Unicode(false)]
    public string ChargeType { get; set; } = null!;

    [Column("invoiceNo")]
    public int InvoiceNo { get; set; }

    [Column("cmno")]
    public int Cmno { get; set; }

    [Column("adjust_id")]
    public int AdjustId { get; set; }

    [Column("credit_type")]
    [StringLength(10)]
    [Unicode(false)]
    public string CreditType { get; set; } = null!;

    [Column("credit_keyno")]
    public int CreditKeyno { get; set; }

    [Column("applied_Amt", TypeName = "money")]
    public decimal? AppliedAmt { get; set; }

    [Column("id")]
    public int Id { get; set; }
}
