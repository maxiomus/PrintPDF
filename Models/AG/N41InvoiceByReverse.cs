using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class N41InvoiceByReverse
{
    public string? ReturnId { get; set; }

    public string? CarrierName { get; set; }

    public string? TrackingNumber { get; set; }

    public string? TrackingUrl { get; set; }

    public string? PublicFileUrl { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? TransactionId { get; set; }

    public int Invoiceno { get; set; }

    public int Cmno { get; set; }

    public string? Status { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public DateTime? CancelDate { get; set; }

    public string Customer { get; set; } = null!;

    public string? BillTo { get; set; }

    public string? ShipTo { get; set; }

    public int? OrderNo { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Misc { get; set; }

    public decimal? Discount { get; set; }

    public decimal? Freight { get; set; }

    public decimal Total { get; set; }

    public decimal? Paidamt { get; set; }

    public string? Term { get; set; }

    public string? Shipvia { get; set; }

    public string? Factor { get; set; }

    public string? Division { get; set; }

    public string? UserName { get; set; }

    public DateTime? UserTime { get; set; }

    public string? Bol { get; set; }

    public int? PrintCount { get; set; }

    public DateTime? LastPrintDate { get; set; }

    public int? Sosno { get; set; }

    public string? Memo { get; set; }

    public string? Housememo { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateTime { get; set; }

    public int? PaymentNo { get; set; }

    public string? Account { get; set; }

    public string? Customerpono { get; set; }

    public string? Memocode { get; set; }

    public string? TmpCustomerpono { get; set; }

    public string? Paymentcode { get; set; }

    public string? ShiptoStore { get; set; }

    public string? Dc { get; set; }

    public string? Void { get; set; }

    public DateTime? VoidDate { get; set; }

    public string? VoidReason { get; set; }

    public string? Salesrep1 { get; set; }

    public decimal? Comrate1 { get; set; }

    public string? Salesrep2 { get; set; }

    public decimal? Comrate2 { get; set; }

    public string? Dept { get; set; }

    public string? User1 { get; set; }

    public string? User2 { get; set; }

    public string? User3 { get; set; }

    public string? User4 { get; set; }

    public DateTime? UserfDate { get; set; }

    public DateTime? EdisentDate { get; set; }

    public string? CommPaid { get; set; }

    public string? Comm1paid { get; set; }

    public string? Comm2paid { get; set; }

    public decimal? PayDiscount { get; set; }

    public decimal? PayWriteoff { get; set; }

    public string? CitSent { get; set; }

    public DateTime? CitSentDate { get; set; }

    public string? CitRef { get; set; }

    public int? QbBatchNo { get; set; }

    public DateTime? QbBatchDate { get; set; }

    public int? QbCmBatchNo { get; set; }

    public DateTime? QbCmBatchDate { get; set; }

    public int? BoxCount { get; set; }

    public int? FactorBatchno { get; set; }

    public decimal? Weight { get; set; }

    public string? CitAppCode { get; set; }

    public decimal? DiscountRate { get; set; }

    public string? Taxcode1 { get; set; }

    public decimal? Taxrate1 { get; set; }

    public decimal? Tax1 { get; set; }

    public string? Taxcode2 { get; set; }

    public decimal? Taxrate2 { get; set; }

    public decimal? Tax2 { get; set; }

    public string? Salesrep3 { get; set; }

    public decimal? Comrate3 { get; set; }

    public string? Salesrep4 { get; set; }

    public decimal? Comrate4 { get; set; }

    public string? Salesrep5 { get; set; }

    public decimal? Comrate5 { get; set; }

    public decimal? Tax { get; set; }

    public int? CurrencyId { get; set; }

    public decimal? CurrencyAmt { get; set; }

    public int? SoldInvoiceno { get; set; }

    public bool CbSentYn { get; set; }

    public DateTime? CbDateTransmitted { get; set; }

    public string? FactorFileCreateYn { get; set; }

    public DateTime? FactorFileCreateDate { get; set; }

    public Guid Rowguid { get; set; }
}
