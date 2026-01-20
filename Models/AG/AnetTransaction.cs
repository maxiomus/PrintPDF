using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class AnetTransaction
{
    public int Id { get; set; }

    public string? TransId { get; set; }

    public DateTime? SubmitTimeUtc { get; set; }

    public DateTime? SubmitTimeLocal { get; set; }

    public int? InvoiceNo { get; set; }

    public string? Customer { get; set; }

    public int? PaymentNo { get; set; }

    public int? OrderNo { get; set; }

    public string? PaymentMethod { get; set; }

    public string? AccountType { get; set; }

    public string? AccountNumber { get; set; }

    public decimal? Amount { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? TransactionType { get; set; }

    public string? TransactionStatus { get; set; }

    public string? ResponseCode { get; set; }

    public string? ResponseReasonCode { get; set; }

    public string? ResponseReasonDesc { get; set; }

    public string? AuthCode { get; set; }

    public string? Avsresponse { get; set; }

    public string? CardCodeResponse { get; set; }

    public string? Cavvresponse { get; set; }
}
