using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_SOSH")]
[Index("Sono", Name = "IX_NVLT_SOSH")]
[Index("Rowguid", Name = "MSmerge_index_341576255", IsUnique = true)]
public partial class SosH
{
    [Key]
    [Column("sosno")]
    public int Sosno { get; set; }

    [Column("sono")]
    public int Sono { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? UpdateUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdateTime { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CreateUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ShipmentDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ActShipmentDate { get; set; }

    [StringLength(4000)]
    public string? Memo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? MemoCode { get; set; }

    [Column("status")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Status { get; set; }

    public int? PrintCount { get; set; }

    [Column("invoiceno")]
    public int? Invoiceno { get; set; }

    [Column("shipTo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ShipTo { get; set; }

    [Column("po_receive_no")]
    public int? PoReceiveNo { get; set; }

    [Column("shipToStore")]
    [StringLength(2)]
    [Unicode(false)]
    public string? ShipToStore { get; set; }

    [Column("dc")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Dc { get; set; }

    [Column("trackingNo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TrackingNo { get; set; }

    [Column("customerPo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CustomerPo { get; set; }

    [Column("cancelDate", TypeName = "datetime")]
    public DateTime? CancelDate { get; set; }

    [Column("dept")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Dept { get; set; }

    [Column("term")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Term { get; set; }

    [Column("discountRate", TypeName = "decimal(18, 4)")]
    public decimal? DiscountRate { get; set; }

    [Column("salesRep1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SalesRep1 { get; set; }

    [Column("comRate1", TypeName = "decimal(18, 4)")]
    public decimal? ComRate1 { get; set; }

    [Column("salesRep2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SalesRep2 { get; set; }

    [Column("comRate2", TypeName = "decimal(18, 4)")]
    public decimal? ComRate2 { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("paymentCode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PaymentCode { get; set; }

    [Column("shipVia")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ShipVia { get; set; }

    [Column("houseMemo")]
    [StringLength(4000)]
    public string? HouseMemo { get; set; }

    [Column("startDate", TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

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

    [Column("BOLNo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Bolno { get; set; }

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

    [Column("taxable")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Taxable { get; set; }

    [Column("tax", TypeName = "decimal(38, 6)")]
    public decimal? Tax { get; set; }

    [Column("subtotal", TypeName = "money")]
    public decimal? Subtotal { get; set; }

    [Column("misc", TypeName = "money")]
    public decimal? Misc { get; set; }

    [Column("discount", TypeName = "money")]
    public decimal? Discount { get; set; }

    [Column("freight", TypeName = "money")]
    public decimal? Freight { get; set; }

    [Column("total", TypeName = "money")]
    public decimal? Total { get; set; }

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

    [Column("spno")]
    public int? Spno { get; set; }

    [Column("mast_cartonno")]
    public int? MastCartonno { get; set; }

    [Column("main_in_mc")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MainInMc { get; set; }

    [Column("rti")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Rti { get; set; }

    [Column("crcd_yn")]
    [StringLength(1)]
    [Unicode(false)]
    public string? CrcdYn { get; set; }

    [Column("crcd_transno")]
    [StringLength(100)]
    [Unicode(false)]
    public string? CrcdTransno { get; set; }

    [Column("boxCount")]
    public int? BoxCount { get; set; }

    [Column("weight", TypeName = "decimal(18, 2)")]
    public decimal? Weight { get; set; }

    [Column("trigger_update")]
    public byte? TriggerUpdate { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
