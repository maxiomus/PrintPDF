using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_payment")]
[Index("Rowguid", Name = "MSmerge_index_633157401", IsUnique = true)]
public partial class Payment
{
    [Column("invoiceno")]
    public int? Invoiceno { get; set; }

    [Column("paymentCode")]
    [StringLength(20)]
    [Unicode(false)]
    public string PaymentCode { get; set; } = null!;

    [Column("amt", TypeName = "money")]
    public decimal Amt { get; set; }

    [Column("cmAmt", TypeName = "money")]
    public decimal? CmAmt { get; set; }

    [Column("totalPaid", TypeName = "money")]
    public decimal? TotalPaid { get; set; }

    [Column("bal", TypeName = "money")]
    public decimal? Bal { get; set; }

    [Column("paymentDate", TypeName = "datetime")]
    public DateTime PaymentDate { get; set; }

    [Column("reference")]
    [StringLength(40)]
    [Unicode(false)]
    public string Reference { get; set; } = null!;

    [Column("memo")]
    [StringLength(4000)]
    [Unicode(false)]
    public string? Memo { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [Key]
    [Column("paymentNo")]
    public int PaymentNo { get; set; }

    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Customer { get; set; }

    [Column("createuser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Createuser { get; set; }

    [Column("createusertime", TypeName = "datetime")]
    public DateTime? Createusertime { get; set; }

    [Column("account")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Account { get; set; }

    [Column("balfwrd", TypeName = "money")]
    public decimal? Balfwrd { get; set; }

    [Column("batchno")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Batchno { get; set; }

    [Column("invref")]
    [StringLength(4000)]
    [Unicode(false)]
    public string? Invref { get; set; }

    [Column("transtype")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Transtype { get; set; }

    [Column("qb_pmt_batch_no")]
    public int? QbPmtBatchNo { get; set; }

    [Column("qb_pmt_batch_date", TypeName = "datetime")]
    public DateTime? QbPmtBatchDate { get; set; }

    [Column("credit_auth")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreditAuth { get; set; }

    [Column("credit_ref")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreditRef { get; set; }

    [Column("credit_avs")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreditAvs { get; set; }

    [Column("credit_cvv2")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreditCvv2 { get; set; }

    [Column("credit_troutD")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreditTroutD { get; set; }

    [Column("total_discount", TypeName = "money")]
    public decimal? TotalDiscount { get; set; }

    [Column("total_writeoff", TypeName = "money")]
    public decimal? TotalWriteoff { get; set; }

    [Column("total_credit", TypeName = "money")]
    public decimal? TotalCredit { get; set; }

    [Column("division")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Division { get; set; }

    [Column("void")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Void { get; set; }

    [Column("voiddate", TypeName = "datetime")]
    public DateTime? Voiddate { get; set; }

    [Column("chkDeposit")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ChkDeposit { get; set; }

    [Column("cancelReason")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CancelReason { get; set; }

    [Column("cancelReasonDate", TypeName = "datetime")]
    public DateTime? CancelReasonDate { get; set; }

    [Column("cmno")]
    public int? Cmno { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
