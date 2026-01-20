using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class CreditMemoItem
{
    public int Cmno { get; set; }

    public short Line { get; set; }

    public string Style { get; set; } = null!;

    public string Color { get; set; } = null!;

    public int Id { get; set; }

    public string Warehouse { get; set; } = null!;

    public decimal? Unit1 { get; set; }

    public decimal? Unit2 { get; set; }

    public decimal? Unit3 { get; set; }

    public decimal? Unit4 { get; set; }

    public decimal? Unit5 { get; set; }

    public decimal? Unit6 { get; set; }

    public decimal? Unit7 { get; set; }

    public decimal? Unit8 { get; set; }

    public decimal? Unit9 { get; set; }

    public decimal? Unit10 { get; set; }

    public decimal? Unit11 { get; set; }

    public decimal? Unit12 { get; set; }

    public decimal? Unit13 { get; set; }

    public decimal? Unit14 { get; set; }

    public decimal? Unit15 { get; set; }

    public decimal? Unit16 { get; set; }

    public decimal? Unit17 { get; set; }

    public decimal? Unit18 { get; set; }

    public decimal? Unit19 { get; set; }

    public decimal? Unit20 { get; set; }

    public decimal? Unit21 { get; set; }

    public decimal? Unit22 { get; set; }

    public decimal? Unit23 { get; set; }

    public decimal? Unit24 { get; set; }

    public decimal? Unit25 { get; set; }

    public decimal? Unit26 { get; set; }

    public decimal? Unit27 { get; set; }

    public decimal? Unit28 { get; set; }

    public decimal? Unit29 { get; set; }

    public decimal? Unit30 { get; set; }

    public decimal? Price { get; set; }

    public decimal? TotalUnit { get; set; }

    public decimal? ExtPrice { get; set; }

    public string? Taxable { get; set; }

    public decimal? TaxRate { get; set; }

    public int? Sono { get; set; }

    public int Sosno { get; set; }

    public string? Memo { get; set; }

    public short? PcsPerBundle { get; set; }

    public short? BundlePerBox { get; set; }

    public short? PcsPerBox { get; set; }

    public int? Numbox { get; set; }

    public string? UserName { get; set; }

    public DateTime? UserTime { get; set; }

    public short? Bun1 { get; set; }

    public short? Bun2 { get; set; }

    public short? Bun3 { get; set; }

    public short? Bun4 { get; set; }

    public short? Bun5 { get; set; }

    public short? Bun6 { get; set; }

    public short? Bun7 { get; set; }

    public short? Bun8 { get; set; }

    public short? Bun9 { get; set; }

    public short? Bun10 { get; set; }

    public short? Bun11 { get; set; }

    public short? Bun12 { get; set; }

    public short? Bun13 { get; set; }

    public short? Bun14 { get; set; }

    public short? Bun15 { get; set; }

    public int? Sodid { get; set; }

    public int? Rano { get; set; }

    public int? Radid { get; set; }

    public string? Salesrep1 { get; set; }

    public string? Salesrep2 { get; set; }

    public decimal? Comrate1 { get; set; }

    public decimal? Comrate2 { get; set; }

    public decimal? OriginalUnit1 { get; set; }

    public decimal? OriginalUnit2 { get; set; }

    public decimal? OriginalUnit3 { get; set; }

    public decimal? OriginalUnit4 { get; set; }

    public decimal? OriginalUnit5 { get; set; }

    public decimal? OriginalUnit6 { get; set; }

    public decimal? OriginalUnit7 { get; set; }

    public decimal? OriginalUnit8 { get; set; }

    public decimal? OriginalUnit9 { get; set; }

    public decimal? OriginalUnit10 { get; set; }

    public decimal? OriginalUnit11 { get; set; }

    public decimal? OriginalUnit12 { get; set; }

    public decimal? OriginalUnit13 { get; set; }

    public decimal? OriginalUnit14 { get; set; }

    public decimal? OriginalUnit15 { get; set; }

    public decimal? OriginalTotalUnit { get; set; }

    public int? DeletedInvoiceNo { get; set; }

    public string? Damagereason { get; set; }

    public string? Bundle { get; set; }

    public int? Totalbun { get; set; }

    public int? SoldInvoiceno { get; set; }

    public string? Intlcurrency { get; set; }

    public decimal? Intlprice { get; set; }

    public decimal? Intlextprice { get; set; }

    public string? Cmreason { get; set; }

    public decimal? Avgcost { get; set; }

    public int? NumOfBundle { get; set; }

    public virtual CreditMemo CmnoNavigation { get; set; } = null!;
}
