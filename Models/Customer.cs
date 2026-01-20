using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_customer")]
[Index("Rowguid", Name = "MSmerge_index_1259151531", IsUnique = true)]
public partial class Customer
{
    [Key]
    [Column("code")]
    [StringLength(20)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [Column("name")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("addr1")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Addr1 { get; set; }

    [Column("addr2")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Addr2 { get; set; }

    [Column("city")]
    [StringLength(50)]
    [Unicode(false)]
    public string? City { get; set; }

    [Column("state")]
    [StringLength(10)]
    [Unicode(false)]
    public string? State { get; set; }

    [Column("zip")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Zip { get; set; }

    [Column("country")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Country { get; set; }

    [Column("phone1")]
    [StringLength(25)]
    [Unicode(false)]
    public string? Phone1 { get; set; }

    [Column("phone2")]
    [StringLength(25)]
    [Unicode(false)]
    public string? Phone2 { get; set; }

    [Column("fax1")]
    [StringLength(25)]
    [Unicode(false)]
    public string? Fax1 { get; set; }

    [Column("fax2")]
    [StringLength(25)]
    [Unicode(false)]
    public string? Fax2 { get; set; }

    [Column("contact1")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Contact1 { get; set; }

    [Column("contact2")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Contact2 { get; set; }

    [Column("title1")]
    [StringLength(40)]
    [Unicode(false)]
    public string? Title1 { get; set; }

    [Column("title2")]
    [StringLength(40)]
    [Unicode(false)]
    public string? Title2 { get; set; }

    [Column("email1")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Email1 { get; set; }

    [Column("email2")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Email2 { get; set; }

    [Column("term")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Term { get; set; }

    [Column("shipvia")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Shipvia { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("division")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Division { get; set; }

    [Column("factor")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Factor { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    [Unicode(false)]
    public string? Memo { get; set; }

    [Column("memo2")]
    [StringLength(4000)]
    [Unicode(false)]
    public string? Memo2 { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("memo_code")]
    [StringLength(20)]
    [Unicode(false)]
    public string? MemoCode { get; set; }

    [Column("factorAcct")]
    [StringLength(20)]
    [Unicode(false)]
    public string? FactorAcct { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ResellerNum { get; set; }

    [Column("salesRep1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SalesRep1 { get; set; }

    [Column("salesRep1Rate", TypeName = "decimal(18, 4)")]
    public decimal? SalesRep1Rate { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CreateUser { get; set; }

    [Column("createDate", TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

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

    [Column("salesRep2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SalesRep2 { get; set; }

    [Column("salesRep2Rate", TypeName = "decimal(18, 4)")]
    public decimal? SalesRep2Rate { get; set; }

    [Column("credit_limit", TypeName = "money")]
    public decimal? CreditLimit { get; set; }

    [Column("active")]
    public int? Active { get; set; }

    [Column("priceLevel")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PriceLevel { get; set; }

    [Column("onOrder", TypeName = "money")]
    public decimal? OnOrder { get; set; }

    [Column("openCredit", TypeName = "money")]
    public decimal? OpenCredit { get; set; }

    [Column("creditExpDate", TypeName = "datetime")]
    public DateTime? CreditExpDate { get; set; }

    [Column("routingGuide")]
    [StringLength(5000)]
    [Unicode(false)]
    public string? RoutingGuide { get; set; }

    [Column("factored")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Factored { get; set; }

    [Column("duns")]
    [StringLength(9)]
    [Unicode(false)]
    public string? Duns { get; set; }

    [Column("po_Required")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PoRequired { get; set; }

    [Column("duplicate_Po")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DuplicatePo { get; set; }

    [Column("duplicate_Style")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DuplicateStyle { get; set; }

    [Column("duplicate_Style_inv_Date", TypeName = "datetime")]
    public DateTime? DuplicateStyleInvDate { get; set; }

    [Column("memoCode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? MemoCode1 { get; set; }

    [Column("so_memo")]
    [StringLength(5000)]
    [Unicode(false)]
    public string? SoMemo { get; set; }

    [Column("inv_memo")]
    [StringLength(5000)]
    [Unicode(false)]
    public string? InvMemo { get; set; }

    [Column("creditCardNo")]
    [StringLength(80)]
    [Unicode(false)]
    public string? CreditCardNo { get; set; }

    [Column("currency")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Currency { get; set; }

    [Column("taxno")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Taxno { get; set; }

    [Column("credit_limit_div")]
    [StringLength(1)]
    [Unicode(false)]
    public string? CreditLimitDiv { get; set; }

    [Column("credit_limit_other", TypeName = "money")]
    public decimal? CreditLimitOther { get; set; }

    [Column("order_discountRate", TypeName = "decimal(18, 4)")]
    public decimal? OrderDiscountRate { get; set; }

    [Column("priority")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Priority { get; set; }

    [Column("shipto_store")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ShiptoStore { get; set; }

    [Column("type")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Type { get; set; }

    [Column("EDIVendorNo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EdivendorNo { get; set; }

    [Column("onHold")]
    [StringLength(2)]
    [Unicode(false)]
    public string? OnHold { get; set; }

    [Column("paymentcode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Paymentcode { get; set; }

    [Column("agingMaxDays")]
    public int? AgingMaxDays { get; set; }

    [Column("invoiced", TypeName = "decimal(18, 0)")]
    public decimal? Invoiced { get; set; }

    [Column("invoiceBallance", TypeName = "decimal(18, 0)")]
    public decimal? InvoiceBallance { get; set; }

    [Column("creditMemo", TypeName = "decimal(18, 0)")]
    public decimal? CreditMemo { get; set; }

    [Column("creditMemoBallance", TypeName = "decimal(18, 0)")]
    public decimal? CreditMemoBallance { get; set; }

    [Column("collector")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Collector { get; set; }

    [Column("user4")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User4 { get; set; }

    [Column("userf_date", TypeName = "datetime")]
    public DateTime? UserfDate { get; set; }

    [Column("orderType")]
    [StringLength(20)]
    [Unicode(false)]
    public string? OrderType { get; set; }

    [Column("to_script")]
    public int? ToScript { get; set; }

    [Column("script_add_date", TypeName = "datetime")]
    public DateTime? ScriptAddDate { get; set; }

    [Column("script_up_user")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ScriptUpUser { get; set; }

    [Column("dept_required")]
    [StringLength(2)]
    [Unicode(false)]
    public string? DeptRequired { get; set; }

    [Column("cit_edi_cust")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CitEdiCust { get; set; }

    [Column("ship_whole")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ShipWhole { get; set; }

    [Column("qb_tranfer")]
    [StringLength(2)]
    [Unicode(false)]
    public string? QbTranfer { get; set; }

    [Column("auto_ucc128")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AutoUcc128 { get; set; }

    [Column("auto_boxcontents")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AutoBoxcontents { get; set; }

    [Column("cbc_edi_cust")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CbcEdiCust { get; set; }

    [Column("bol_spec_instr")]
    [StringLength(500)]
    public string? BolSpecInstr { get; set; }

    [Column("taxcode1")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Taxcode1 { get; set; }

    [Column("taxid1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Taxid1 { get; set; }

    [Column("taxable1")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Taxable1 { get; set; }

    [Column("taxcode2")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Taxcode2 { get; set; }

    [Column("taxid2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Taxid2 { get; set; }

    [Column("taxable2")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Taxable2 { get; set; }

    [Column("federalid")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Federalid { get; set; }

    [Column("dba")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Dba { get; set; }

    [Column("salesrep3")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep3 { get; set; }

    [Column("salesRep3Rate", TypeName = "decimal(18, 4)")]
    public decimal? SalesRep3Rate { get; set; }

    [Column("salesrep4")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep4 { get; set; }

    [Column("salesRep4Rate", TypeName = "decimal(18, 4)")]
    public decimal? SalesRep4Rate { get; set; }

    [Column("salesrep5")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Salesrep5 { get; set; }

    [Column("salesRep5Rate", TypeName = "decimal(18, 4)")]
    public decimal? SalesRep5Rate { get; set; }

    [Column("edi_customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string? EdiCustomer { get; set; }

    [Column("bol_need")]
    [StringLength(1)]
    [Unicode(false)]
    public string? BolNeed { get; set; }

    [Column("soonbulk")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Soonbulk { get; set; }

    [Column("web_password")]
    [StringLength(50)]
    [Unicode(false)]
    public string? WebPassword { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Agent { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? InvoicePrint { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? InvoiceEmail { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? InvoiceEmailAddress { get; set; }

    [Column("to_wh")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ToWh { get; set; }

    [Column("auto_packlist")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AutoPacklist { get; set; }

    [Column("allowance", TypeName = "decimal(6, 2)")]
    public decimal? Allowance { get; set; }

    [Column("bonus_allowance", TypeName = "decimal(6, 2)")]
    public decimal? BonusAllowance { get; set; }

    [Column("territory")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Territory { get; set; }

    [Column("avg_pmt_date", TypeName = "datetime")]
    public DateTime? AvgPmtDate { get; set; }

    [Column("dropship")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Dropship { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
    
}
