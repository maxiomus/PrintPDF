using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_inventory")]
[Index("Rowguid", Name = "MSmerge_index_417488616", IsUnique = true)]
public partial class Inventory
{
    [Column("logno")]
    public int Logno { get; set; }

    [Column("ref")]
    [StringLength(20)]
    [Unicode(false)]
    public string Ref { get; set; } = null!;

    [Column("logdate", TypeName = "datetime")]
    public DateTime? Logdate { get; set; }

    [Column("style")]
    [StringLength(20)]
    [Unicode(false)]
    public string Style { get; set; } = null!;

    [Column("color")]
    [StringLength(20)]
    [Unicode(false)]
    public string Color { get; set; } = null!;

    [Column("wareHouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string WareHouse { get; set; } = null!;

    [Column("unit1", TypeName = "decimal(38, 2)")]
    public decimal? Unit1 { get; set; }

    [Column("unit2", TypeName = "decimal(38, 2)")]
    public decimal? Unit2 { get; set; }

    [Column("unit3", TypeName = "decimal(38, 2)")]
    public decimal? Unit3 { get; set; }

    [Column("unit4", TypeName = "decimal(38, 2)")]
    public decimal? Unit4 { get; set; }

    [Column("unit5", TypeName = "decimal(38, 2)")]
    public decimal? Unit5 { get; set; }

    [Column("unit6", TypeName = "decimal(38, 2)")]
    public decimal? Unit6 { get; set; }

    [Column("unit7", TypeName = "decimal(38, 2)")]
    public decimal? Unit7 { get; set; }

    [Column("unit8", TypeName = "decimal(38, 2)")]
    public decimal? Unit8 { get; set; }

    [Column("unit9", TypeName = "decimal(38, 2)")]
    public decimal? Unit9 { get; set; }

    [Column("unit10", TypeName = "decimal(38, 2)")]
    public decimal? Unit10 { get; set; }

    [Column("unit11", TypeName = "decimal(38, 2)")]
    public decimal? Unit11 { get; set; }

    [Column("unit12", TypeName = "decimal(38, 2)")]
    public decimal? Unit12 { get; set; }

    [Column("unit13", TypeName = "decimal(38, 2)")]
    public decimal? Unit13 { get; set; }

    [Column("unit14", TypeName = "decimal(38, 2)")]
    public decimal? Unit14 { get; set; }

    [Column("unit15", TypeName = "decimal(38, 2)")]
    public decimal? Unit15 { get; set; }

    [Column("unit16", TypeName = "decimal(38, 2)")]
    public decimal? Unit16 { get; set; }

    [Column("unit17", TypeName = "decimal(38, 2)")]
    public decimal? Unit17 { get; set; }

    [Column("unit18", TypeName = "decimal(38, 2)")]
    public decimal? Unit18 { get; set; }

    [Column("unit19", TypeName = "decimal(38, 2)")]
    public decimal? Unit19 { get; set; }

    [Column("unit20", TypeName = "decimal(38, 2)")]
    public decimal? Unit20 { get; set; }

    [Column("unit21", TypeName = "decimal(38, 2)")]
    public decimal? Unit21 { get; set; }

    [Column("unit22", TypeName = "decimal(38, 2)")]
    public decimal? Unit22 { get; set; }

    [Column("unit23", TypeName = "decimal(38, 2)")]
    public decimal? Unit23 { get; set; }

    [Column("unit24", TypeName = "decimal(38, 2)")]
    public decimal? Unit24 { get; set; }

    [Column("unit25", TypeName = "decimal(38, 2)")]
    public decimal? Unit25 { get; set; }

    [Column("unit26", TypeName = "decimal(38, 2)")]
    public decimal? Unit26 { get; set; }

    [Column("unit27", TypeName = "decimal(38, 2)")]
    public decimal? Unit27 { get; set; }

    [Column("unit28", TypeName = "decimal(38, 2)")]
    public decimal? Unit28 { get; set; }

    [Column("unit29", TypeName = "decimal(38, 2)")]
    public decimal? Unit29 { get; set; }

    [Column("unit30", TypeName = "decimal(38, 2)")]
    public decimal? Unit30 { get; set; }

    [Column("totalUnit", TypeName = "decimal(38, 2)")]
    public decimal? TotalUnit { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [Column("cutno")]
    public int? Cutno { get; set; }

    [Column("pino")]
    public int? Pino { get; set; }

    [Column("damageReason")]
    [StringLength(20)]
    [Unicode(false)]
    public string? DamageReason { get; set; }

    [Key]
    [Column("inventoryId")]
    public int InventoryId { get; set; }

    [Column("po_receive_no")]
    public int? PoReceiveNo { get; set; }

    [Column("pono")]
    public int? Pono { get; set; }

    [Column("status")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("location")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Location { get; set; }

    [Column("bundle")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Bundle { get; set; }

    [Column("pcsPerBundle")]
    public short? PcsPerBundle { get; set; }

    [Column("bundlePerBox")]
    public short? BundlePerBox { get; set; }

    [Column("pcsPerBox")]
    public short? PcsPerBox { get; set; }

    [Column("numBox")]
    public int? NumBox { get; set; }

    [Column("price", TypeName = "money")]
    public decimal? Price { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    public string? Memo { get; set; }

    [Column("bun1")]
    public short? Bun1 { get; set; }

    [Column("bun2")]
    public short? Bun2 { get; set; }

    [Column("bun3")]
    public short? Bun3 { get; set; }

    [Column("bun4")]
    public short? Bun4 { get; set; }

    [Column("bun5")]
    public short? Bun5 { get; set; }

    [Column("bun6")]
    public short? Bun6 { get; set; }

    [Column("bun7")]
    public short? Bun7 { get; set; }

    [Column("bun8")]
    public short? Bun8 { get; set; }

    [Column("bun9")]
    public short? Bun9 { get; set; }

    [Column("bun10")]
    public short? Bun10 { get; set; }

    [Column("bun11")]
    public short? Bun11 { get; set; }

    [Column("bun12")]
    public short? Bun12 { get; set; }

    [Column("bun13")]
    public short? Bun13 { get; set; }

    [Column("bun14")]
    public short? Bun14 { get; set; }

    [Column("bun15")]
    public short? Bun15 { get; set; }

    [Column("ratioID")]
    public int? RatioId { get; set; }

    [Column("detaildescr")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Detaildescr { get; set; }

    [Column("processNo")]
    public int? ProcessNo { get; set; }

    [Column("podId")]
    public int? PodId { get; set; }

    [Column("previouscolor")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Previouscolor { get; set; }

    [Column("pocl")]
    [StringLength(2)]
    [Unicode(false)]
    public string? Pocl { get; set; }

    [Column("poclUnit1", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit1 { get; set; }

    [Column("poclUnit2", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit2 { get; set; }

    [Column("poclUnit3", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit3 { get; set; }

    [Column("poclUnit4", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit4 { get; set; }

    [Column("poclUnit5", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit5 { get; set; }

    [Column("poclUnit6", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit6 { get; set; }

    [Column("poclUnit7", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit7 { get; set; }

    [Column("poclUnit8", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit8 { get; set; }

    [Column("poclUnit9", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit9 { get; set; }

    [Column("poclUnit10", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit10 { get; set; }

    [Column("poclUnit11", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit11 { get; set; }

    [Column("poclUnit12", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit12 { get; set; }

    [Column("poclUnit13", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit13 { get; set; }

    [Column("poclUnit14", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit14 { get; set; }

    [Column("poclUnit15", TypeName = "decimal(38, 2)")]
    public decimal? PoclUnit15 { get; set; }

    [Column("poclUsed")]
    [StringLength(2)]
    [Unicode(false)]
    public string? PoclUsed { get; set; }

    [Column("poclStyle")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PoclStyle { get; set; }

    [Column("poclColor")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PoclColor { get; set; }

    [Column("updateDate", TypeName = "datetime")]
    public DateTime? UpdateDate { get; set; }

    [Column("totalBun")]
    public int? TotalBun { get; set; }

    [Column("alter_pack")]
    [StringLength(10)]
    [Unicode(false)]
    public string? AlterPack { get; set; }

    [Column("pr_line")]
    public int? PrLine { get; set; }

    [Column("pr_orderno")]
    public int? PrOrderno { get; set; }

    [Column("vendor")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vendor { get; set; }

    [Column("prdid")]
    public int? Prdid { get; set; }

    [Column("damage_pr_line")]
    public int? DamagePrLine { get; set; }

    [Column("damage_pr_orderno")]
    public int? DamagePrOrderno { get; set; }

    [Column("damage_location")]
    [StringLength(10)]
    [Unicode(false)]
    public string? DamageLocation { get; set; }

    [Column("damage_prdid")]
    public int? DamagePrdid { get; set; }

    [Column("lotno")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Lotno { get; set; }

    [Column("pr_startdate", TypeName = "datetime")]
    public DateTime? PrStartdate { get; set; }

    [Column("pr_canceldate", TypeName = "datetime")]
    public DateTime? PrCanceldate { get; set; }

    [Column("pr_finished")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PrFinished { get; set; }

    [Column("pr_no")]
    public int? PrNo { get; set; }

    [Column("top_due_date", TypeName = "datetime")]
    public DateTime? TopDueDate { get; set; }

    [Column("pr_issue")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PrIssue { get; set; }

    [Column("pr_issuedate", TypeName = "datetime")]
    public DateTime? PrIssuedate { get; set; }

    [Column("terms")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Terms { get; set; }

    [Column("shipvia")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Shipvia { get; set; }

    [Column("pr_shipto")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PrShipto { get; set; }

    [Column("bill_execlude")]
    [StringLength(1)]
    [Unicode(false)]
    public string? BillExeclude { get; set; }

    [Column("dmg_short")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DmgShort { get; set; }

    [Column("vscdId")]
    public int? VscdId { get; set; }

    [Column("mobile_fu")]
    public int? MobileFu { get; set; }

    [Column("poclid")]
    public int? Poclid { get; set; }

    [Column("adjustment")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Adjustment { get; set; }

    [Column("actual_yn")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ActualYn { get; set; }

    [Column("polid")]
    public int? Polid { get; set; }

    [Column("transferno")]
    public int? Transferno { get; set; }

    [Column("wh_transfer")]
    [StringLength(1)]
    [Unicode(false)]
    public string? WhTransfer { get; set; }

    [Column("transfer_id")]
    public int? TransferId { get; set; }

    [Column("updateUser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UpdateUser { get; set; }

    [Column("Prof_Group")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ProfGroup { get; set; }

    [Column("Prof_Code")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ProfCode { get; set; }

    [Column("custom_entry")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CustomEntry { get; set; }

    [Column("inb_receiveno")]
    public int? InbReceiveno { get; set; }

    public int? Bomid { get; set; }

    [Column("Out_allocno")]
    public int? OutAllocno { get; set; }

    [Column("yard_base")]
    [StringLength(1)]
    [Unicode(false)]
    public string? YardBase { get; set; }

    [Column("receiving_loc")]
    [StringLength(1)]
    [Unicode(false)]
    public string? ReceivingLoc { get; set; }

    [Column("location_memo")]
    [StringLength(500)]
    public string? LocationMemo { get; set; }

    [Column("avgcost", TypeName = "money")]
    public decimal? Avgcost { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
