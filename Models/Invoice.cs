using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Invoiceno", "Cmno")]
[Table("NVLT_INV")]
[Index("Rowguid", Name = "MSmerge_index_850102069", IsUnique = true)]
public partial class Invoice
{
    [Key]
    [Column("invoiceno")]
    public int Invoiceno { get; set; }

    [Key]
    [Column("CMNO")]
    public int Cmno { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("invoiceDate", TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [Column("cancelDate", TypeName = "datetime")]
    public DateTime? CancelDate { get; set; }

    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string Customer { get; set; } = null!;

    [Column("billTo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? BillTo { get; set; }

    [Column("shipTo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ShipTo { get; set; }

    [Column("orderNO")]
    public int? OrderNo { get; set; }

    [Column("subtotal", TypeName = "money")]
    public decimal? Subtotal { get; set; }

    [Column("misc", TypeName = "money")]
    public decimal? Misc { get; set; }

    [Column("discount", TypeName = "money")]
    public decimal? Discount { get; set; }

    [Column("freight", TypeName = "money")]
    public decimal? Freight { get; set; }

    [Column("total", TypeName = "money")]
    public decimal Total { get; set; }

    [Column("paidamt", TypeName = "money")]
    public decimal? Paidamt { get; set; }

    [Column("term")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Term { get; set; }

    [Column("shipvia")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Shipvia { get; set; }

    [Column("factor")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Factor { get; set; }

    [Column("division")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Division { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [Column("bol")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Bol { get; set; }

    [Column("printCount")]
    public int? PrintCount { get; set; }

    [Column("lastPrintDate", TypeName = "datetime")]
    public DateTime? LastPrintDate { get; set; }

    [Column("sosno")]
    public int? Sosno { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    public string? Memo { get; set; }

    [Column("housememo")]
    [StringLength(4000)]
    public string? Housememo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CreateUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreateTime { get; set; }

    [Column("paymentNo")]
    public int? PaymentNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Account { get; set; }

    [Column("customerpono")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Customerpono { get; set; }

    [Column("memocode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Memocode { get; set; }

    [Column("Tmp_customerpono")]
    [StringLength(20)]
    [Unicode(false)]
    public string? TmpCustomerpono { get; set; }

    [Column("paymentcode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Paymentcode { get; set; }

    [Column("shiptoStore")]
    [StringLength(2)]
    [Unicode(false)]
    public string? ShiptoStore { get; set; }

    [Column("dc")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Dc { get; set; }

    [Column("void")]
    [StringLength(2)]
    [Unicode(false)]
    public string? Void { get; set; }

    [Column("voidDate", TypeName = "datetime")]
    public DateTime? VoidDate { get; set; }

    [Column("voidReason")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VoidReason { get; set; }

    [Column("salesrep1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep1 { get; set; }

    [Column("comrate1", TypeName = "decimal(18, 4)")]
    public decimal? Comrate1 { get; set; }

    [Column("salesrep2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep2 { get; set; }

    [Column("comrate2", TypeName = "decimal(18, 4)")]
    public decimal? Comrate2 { get; set; }

    [Column("dept")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Dept { get; set; }

    [Column("user1")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User1 { get; set; }

    [Column("user2")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User2 { get; set; }

    [Column("user3")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User3 { get; set; }

    [Column("user4")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User4 { get; set; }

    [Column("userf_date", TypeName = "datetime")]
    public DateTime? UserfDate { get; set; }

    [Column("EDISentDate", TypeName = "datetime")]
    public DateTime? EdisentDate { get; set; }

    [Column("comm_paid")]
    [StringLength(1)]
    [Unicode(false)]
    public string? CommPaid { get; set; }

    [Column("comm1paid")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Comm1paid { get; set; }

    [Column("comm2paid")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Comm2paid { get; set; }

    [Column("pay_discount", TypeName = "money")]
    public decimal? PayDiscount { get; set; }

    [Column("pay_writeoff", TypeName = "money")]
    public decimal? PayWriteoff { get; set; }

    [Column("CIT_Sent")]
    [StringLength(2)]
    [Unicode(false)]
    public string? CitSent { get; set; }

    [Column("CIT_Sent_date", TypeName = "datetime")]
    public DateTime? CitSentDate { get; set; }

    [Column("cit_ref")]
    [StringLength(22)]
    [Unicode(false)]
    public string? CitRef { get; set; }

    [Column("qb_batch_no")]
    public int? QbBatchNo { get; set; }

    [Column("qb_batch_date", TypeName = "datetime")]
    public DateTime? QbBatchDate { get; set; }

    [Column("qb_cm_batch_no")]
    public int? QbCmBatchNo { get; set; }

    [Column("qb_cm_batch_date", TypeName = "datetime")]
    public DateTime? QbCmBatchDate { get; set; }

    [Column("boxCount")]
    public int? BoxCount { get; set; }

    [Column("factor_batchno")]
    public int? FactorBatchno { get; set; }

    [Column("weight", TypeName = "decimal(18, 2)")]
    public decimal? Weight { get; set; }

    [Column("cit_app_code")]
    [StringLength(10)]
    [Unicode(false)]
    public string? CitAppCode { get; set; }

    [Column("discountRate", TypeName = "decimal(18, 4)")]
    public decimal? DiscountRate { get; set; }

    [Column("taxcode1")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Taxcode1 { get; set; }

    [Column("taxrate1", TypeName = "decimal(18, 4)")]
    public decimal? Taxrate1 { get; set; }

    [Column("tax1", TypeName = "money")]
    public decimal? Tax1 { get; set; }

    [Column("taxcode2")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Taxcode2 { get; set; }

    [Column("taxrate2", TypeName = "decimal(18, 4)")]
    public decimal? Taxrate2 { get; set; }

    [Column("tax2", TypeName = "money")]
    public decimal? Tax2 { get; set; }

    [Column("salesrep3")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep3 { get; set; }

    [Column("comrate3", TypeName = "decimal(18, 4)")]
    public decimal? Comrate3 { get; set; }

    [Column("salesrep4")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep4 { get; set; }

    [Column("comrate4", TypeName = "decimal(18, 4)")]
    public decimal? Comrate4 { get; set; }

    [Column("salesrep5")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep5 { get; set; }

    [Column("comrate5", TypeName = "decimal(18, 4)")]
    public decimal? Comrate5 { get; set; }

    [Column("tax", TypeName = "decimal(38, 6)")]
    public decimal? Tax { get; set; }

    [Column("currency_id")]
    public int? CurrencyId { get; set; }

    [Column("currency_amt", TypeName = "money")]
    public decimal? CurrencyAmt { get; set; }

    [Column("sold_invoiceno")]
    public int? SoldInvoiceno { get; set; }

    [Column("CB_SentYN")]
    public bool CbSentYn { get; set; }

    [Column("CB_DateTransmitted", TypeName = "datetime")]
    public DateTime? CbDateTransmitted { get; set; }

    [Column("factor_file_createYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? FactorFileCreateYn { get; set; }

    [Column("factor_file_createDate", TypeName = "datetime")]
    public DateTime? FactorFileCreateDate { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
