using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_SOH")]
[Index("Rowguid", Name = "MSmerge_index_603149194", IsUnique = true)]
public partial class SOH
{
    public SOH()
    {
        this.SODs = new HashSet<SOD>();
    }

    [Key]
    [Column("orderno")]
    public int Orderno { get; set; }

    [Column("orderDate", TypeName = "datetime")]
    public DateTime? OrderDate { get; set; }

    [Column("startDate", TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column("cancelDate", TypeName = "datetime")]
    public DateTime? CancelDate { get; set; }

    [Column("type")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Type { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Customer { get; set; }

    [Column("billTo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? BillTo { get; set; }

    [Column("shipTo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ShipTo { get; set; }

    [Column("dept")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Dept { get; set; }

    [Column("PO")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Po { get; set; }

    [Column("releaseNo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ReleaseNo { get; set; }

    [Column("division")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Division { get; set; }

    [Column("shipVia")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ShipVia { get; set; }

    [Column("term")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Term { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    public string? Memo { get; set; }

    [Column("houseMemo")]
    [StringLength(4000)]
    public string? HouseMemo { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [Column("bulkOrder")]
    [StringLength(1)]
    [Unicode(false)]
    public string? BulkOrder { get; set; }

    [Column("box")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Box { get; set; }

    [Column("currency")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Currency { get; set; }

    [Column("cancelReason")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CancelReason { get; set; }

    [Column("orderDecision")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OrderDecision { get; set; }

    [Column("discountRate", TypeName = "decimal(18, 4)")]
    public decimal? DiscountRate { get; set; }

    [Column("memoCode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? MemoCode { get; set; }

    [Column("housePo")]
    public int? HousePo { get; set; }

    [Column("void")]
    public int? Void { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? UpdateUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdateTime { get; set; }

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

    [Column("factor")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Factor { get; set; }

    public int? Invoiceno { get; set; }

    [Column("voiddate", TypeName = "datetime")]
    public DateTime? Voiddate { get; set; }

    [Column("cancelReasonDate", TypeName = "datetime")]
    public DateTime? CancelReasonDate { get; set; }

    [Column("routingGuide")]
    [Unicode(false)]
    public string? RoutingGuide { get; set; }

    [Column("priceLevel")]
    [StringLength(5)]
    [Unicode(false)]
    public string? PriceLevel { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("systemUpdated")]
    [StringLength(2)]
    [Unicode(false)]
    public string? SystemUpdated { get; set; }

    [Column("shipToStore")]
    [StringLength(2)]
    [Unicode(false)]
    public string? ShipToStore { get; set; }

    [Column("dc")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Dc { get; set; }

    [Column("paymentcode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Paymentcode { get; set; }

    [Column("print_count")]
    public int? PrintCount { get; set; }

    [Column("bulkOrderNo")]
    public int? BulkOrderNo { get; set; }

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

    [Column("so_credit_decline")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SoCreditDecline { get; set; }

    [Column("so_credit_apprv")]
    [StringLength(1)]
    [Unicode(false)]
    public string? SoCreditApprv { get; set; }

    [Column("cit_app_code")]
    [StringLength(5)]
    [Unicode(false)]
    public string? CitAppCode { get; set; }

    [Column("cit_ref_no")]
    [StringLength(22)]
    [Unicode(false)]
    public string? CitRefNo { get; set; }

    [Column("cit_ref_date", TypeName = "datetime")]
    public DateTime? CitRefDate { get; set; }

    [Column("ship_whole")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ShipWhole { get; set; }

    [Column("ccard_num")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CcardNum { get; set; }

    [Column("ccard_expdt")]
    [StringLength(10)]
    [Unicode(false)]
    public string? CcardExpdt { get; set; }

    [Column("ccard_ccv")]
    [StringLength(10)]
    [Unicode(false)]
    public string? CcardCcv { get; set; }

    [Column("freight", TypeName = "money")]
    public decimal? Freight { get; set; }

    [Column("misc", TypeName = "money")]
    public decimal? Misc { get; set; }

    [Column("last_four")]
    [StringLength(300)]
    [Unicode(false)]
    public string? LastFour { get; set; }

    [Column("transaction_id")]
    [StringLength(255)]
    [Unicode(false)]
    public string? TransactionId { get; set; }

    [Column("card_exp")]
    [StringLength(5)]
    [Unicode(false)]
    public string? CardExp { get; set; }

    [Column("card_issuer")]
    [StringLength(25)]
    [Unicode(false)]
    public string? CardIssuer { get; set; }

    [Column("factor_batchno")]
    public int? FactorBatchno { get; set; }

    [Column("factor_app_amt", TypeName = "money")]
    public decimal? FactorAppAmt { get; set; }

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

    [Column("group_pono")]
    [StringLength(20)]
    [Unicode(false)]
    public string? GroupPono { get; set; }

    [Column("edi_n1_st_name")]
    [StringLength(100)]
    [Unicode(false)]
    public string? EdiN1StName { get; set; }

    [Column("factorAcctNum")]
    [StringLength(20)]
    [Unicode(false)]
    public string? FactorAcctNum { get; set; }

    [Column("cshold")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Cshold { get; set; }

    [Column("cust_division")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CustDivision { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Agent { get; set; }

    [Column("maximum_pickamt", TypeName = "decimal(38, 2)")]
    public decimal? MaximumPickamt { get; set; }

    [Column("taxable1")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Taxable1 { get; set; }

    [Column("taxable2")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Taxable2 { get; set; }

    [Column("exclude_freight")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ExcludeFreight { get; set; }

    [Column("double_freight")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DoubleFreight { get; set; }

    [Column("iPod_pDupNum")]
    public int? IPodPDupNum { get; set; }

    [Column("tradeshow")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tradeshow { get; set; }

    [Column("user6")]
    [StringLength(1)]
    [Unicode(false)]
    public string? User6 { get; set; }

    [Column("additionalRate", TypeName = "decimal(18, 4)")]
    public decimal? AdditionalRate { get; set; }

    [Column("prepay")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Prepay { get; set; }

    [Column("email_proforma")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EmailProforma { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }

    public virtual ICollection<SOD>? SODs { get; set; }
}
