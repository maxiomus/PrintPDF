using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Style", "Color")]
[Table("NVLT_styleColor")]
[Index("Rowguid", Name = "MSmerge_index_663673412", IsUnique = true)]
public partial class StyleColor
{
    public StyleColor() 
    { 
        
    }

    [Key]
    [Column("style")]
    [StringLength(20)]
    [Unicode(false)]
    public string Style { get; set; } = null!;

    [Key]
    [Column("color")]
    [StringLength(20)]
    [Unicode(false)]
    public string Color { get; set; } = null!;

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("location")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Location { get; set; }

    [Column("cost", TypeName = "money")]
    public decimal? Cost { get; set; }

    [Column("availableDate", TypeName = "datetime")]
    public DateTime? AvailableDate { get; set; }

    [Column("price1", TypeName = "money")]
    public decimal? Price1 { get; set; }

    [Column("price2", TypeName = "money")]
    public decimal? Price2 { get; set; }

    [Column("price3", TypeName = "money")]
    public decimal? Price3 { get; set; }

    [Column("price4", TypeName = "money")]
    public decimal? Price4 { get; set; }

    [Column("price5", TypeName = "money")]
    public decimal? Price5 { get; set; }

    [Column("userName")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column("userTime", TypeName = "datetime")]
    public DateTime? UserTime { get; set; }

    [Column("season")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Season { get; set; }

    [Column("oh1", TypeName = "decimal(38, 2)")]
    public decimal? Oh1 { get; set; }

    [Column("oh2", TypeName = "decimal(38, 2)")]
    public decimal? Oh2 { get; set; }

    [Column("oh3", TypeName = "decimal(38, 2)")]
    public decimal? Oh3 { get; set; }

    [Column("oh4", TypeName = "decimal(38, 2)")]
    public decimal? Oh4 { get; set; }

    [Column("oh5", TypeName = "decimal(38, 2)")]
    public decimal? Oh5 { get; set; }

    [Column("oh6", TypeName = "decimal(38, 2)")]
    public decimal? Oh6 { get; set; }

    [Column("oh7", TypeName = "decimal(38, 2)")]
    public decimal? Oh7 { get; set; }

    [Column("oh8", TypeName = "decimal(38, 2)")]
    public decimal? Oh8 { get; set; }

    [Column("oh9", TypeName = "decimal(38, 2)")]
    public decimal? Oh9 { get; set; }

    [Column("oh10", TypeName = "decimal(38, 2)")]
    public decimal? Oh10 { get; set; }

    [Column("oh11", TypeName = "decimal(38, 2)")]
    public decimal? Oh11 { get; set; }

    [Column("oh12", TypeName = "decimal(38, 2)")]
    public decimal? Oh12 { get; set; }

    [Column("oh13", TypeName = "decimal(38, 2)")]
    public decimal? Oh13 { get; set; }

    [Column("oh14", TypeName = "decimal(38, 2)")]
    public decimal? Oh14 { get; set; }

    [Column("oh15", TypeName = "decimal(38, 2)")]
    public decimal? Oh15 { get; set; }

    [Column("ohs", TypeName = "decimal(38, 2)")]
    public decimal? Ohs { get; set; }

    [Column("order1", TypeName = "decimal(38, 2)")]
    public decimal? Order1 { get; set; }

    [Column("order2", TypeName = "decimal(38, 2)")]
    public decimal? Order2 { get; set; }

    [Column("order3", TypeName = "decimal(38, 2)")]
    public decimal? Order3 { get; set; }

    [Column("order4", TypeName = "decimal(38, 2)")]
    public decimal? Order4 { get; set; }

    [Column("order5", TypeName = "decimal(38, 2)")]
    public decimal? Order5 { get; set; }

    [Column("order6", TypeName = "decimal(38, 2)")]
    public decimal? Order6 { get; set; }

    [Column("order7", TypeName = "decimal(38, 2)")]
    public decimal? Order7 { get; set; }

    [Column("order8", TypeName = "decimal(38, 2)")]
    public decimal? Order8 { get; set; }

    [Column("order9", TypeName = "decimal(38, 2)")]
    public decimal? Order9 { get; set; }

    [Column("order10", TypeName = "decimal(38, 2)")]
    public decimal? Order10 { get; set; }

    [Column("order11", TypeName = "decimal(38, 2)")]
    public decimal? Order11 { get; set; }

    [Column("order12", TypeName = "decimal(38, 2)")]
    public decimal? Order12 { get; set; }

    [Column("order13", TypeName = "decimal(38, 2)")]
    public decimal? Order13 { get; set; }

    [Column("order14", TypeName = "decimal(38, 2)")]
    public decimal? Order14 { get; set; }

    [Column("order15", TypeName = "decimal(38, 2)")]
    public decimal? Order15 { get; set; }

    [Column("orders", TypeName = "decimal(38, 2)")]
    public decimal? Orders { get; set; }

    [Column("it1", TypeName = "decimal(38, 2)")]
    public decimal? It1 { get; set; }

    [Column("it2", TypeName = "decimal(38, 2)")]
    public decimal? It2 { get; set; }

    [Column("it3", TypeName = "decimal(38, 2)")]
    public decimal? It3 { get; set; }

    [Column("it4", TypeName = "decimal(38, 2)")]
    public decimal? It4 { get; set; }

    [Column("it5", TypeName = "decimal(38, 2)")]
    public decimal? It5 { get; set; }

    [Column("it6", TypeName = "decimal(38, 2)")]
    public decimal? It6 { get; set; }

    [Column("it7", TypeName = "decimal(38, 2)")]
    public decimal? It7 { get; set; }

    [Column("it8", TypeName = "decimal(38, 2)")]
    public decimal? It8 { get; set; }

    [Column("it9", TypeName = "decimal(38, 2)")]
    public decimal? It9 { get; set; }

    [Column("it10", TypeName = "decimal(38, 2)")]
    public decimal? It10 { get; set; }

    [Column("it11", TypeName = "decimal(38, 2)")]
    public decimal? It11 { get; set; }

    [Column("it12", TypeName = "decimal(38, 2)")]
    public decimal? It12 { get; set; }

    [Column("it13", TypeName = "decimal(38, 2)")]
    public decimal? It13 { get; set; }

    [Column("it14", TypeName = "decimal(38, 2)")]
    public decimal? It14 { get; set; }

    [Column("it15", TypeName = "decimal(38, 2)")]
    public decimal? It15 { get; set; }

    [Column("its", TypeName = "decimal(38, 2)")]
    public decimal? Its { get; set; }

    [Column("po1", TypeName = "decimal(38, 2)")]
    public decimal? Po1 { get; set; }

    [Column("po2", TypeName = "decimal(38, 2)")]
    public decimal? Po2 { get; set; }

    [Column("po3", TypeName = "decimal(38, 2)")]
    public decimal? Po3 { get; set; }

    [Column("po4", TypeName = "decimal(38, 2)")]
    public decimal? Po4 { get; set; }

    [Column("po5", TypeName = "decimal(38, 2)")]
    public decimal? Po5 { get; set; }

    [Column("po6", TypeName = "decimal(38, 2)")]
    public decimal? Po6 { get; set; }

    [Column("po7", TypeName = "decimal(38, 2)")]
    public decimal? Po7 { get; set; }

    [Column("po8", TypeName = "decimal(38, 2)")]
    public decimal? Po8 { get; set; }

    [Column("po9", TypeName = "decimal(38, 2)")]
    public decimal? Po9 { get; set; }

    [Column("po10", TypeName = "decimal(38, 2)")]
    public decimal? Po10 { get; set; }

    [Column("po11", TypeName = "decimal(38, 2)")]
    public decimal? Po11 { get; set; }

    [Column("po12", TypeName = "decimal(38, 2)")]
    public decimal? Po12 { get; set; }

    [Column("po13", TypeName = "decimal(38, 2)")]
    public decimal? Po13 { get; set; }

    [Column("po14", TypeName = "decimal(38, 2)")]
    public decimal? Po14 { get; set; }

    [Column("po15", TypeName = "decimal(38, 2)")]
    public decimal? Po15 { get; set; }

    [Column("pos", TypeName = "decimal(38, 2)")]
    public decimal? Pos { get; set; }

    [Column("division")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Division { get; set; }

    [Column("grp")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Grp { get; set; }

    [Column("lot")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Lot { get; set; }

    [Column("leadTime")]
    public short? LeadTime { get; set; }

    [Column("vendorPartNo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorPartNo { get; set; }

    [Column("shrinkWidth", TypeName = "decimal(18, 2)")]
    public decimal? ShrinkWidth { get; set; }

    [Column("shrinkHeight", TypeName = "decimal(18, 2)")]
    public decimal? ShrinkHeight { get; set; }

    [Column("width", TypeName = "decimal(18, 2)")]
    public decimal? Width { get; set; }

    [Column("cost1", TypeName = "money")]
    public decimal? Cost1 { get; set; }

    [Column("cost2", TypeName = "money")]
    public decimal? Cost2 { get; set; }

    [Column("avgCost", TypeName = "money")]
    public decimal? AvgCost { get; set; }

    [Column("stdCost", TypeName = "money")]
    public decimal? StdCost { get; set; }

    [Column("vendorColor1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorColor1 { get; set; }

    [Column("vendorColor2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorColor2 { get; set; }

    [Column("vendorColor3")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorColor3 { get; set; }

    [Column("actualWidth", TypeName = "decimal(18, 2)")]
    public decimal? ActualWidth { get; set; }

    [Column("active")]
    [StringLength(2)]
    [Unicode(false)]
    public string? Active { get; set; }

    [Column("fabcontent")]
    [StringLength(40)]
    [Unicode(false)]
    public string? Fabcontent { get; set; }

    [Column("vendDesign1")]
    [StringLength(12)]
    [Unicode(false)]
    public string? VendDesign1 { get; set; }

    [Column("vendDesign2")]
    [StringLength(12)]
    [Unicode(false)]
    public string? VendDesign2 { get; set; }

    [Column("vendDesign3")]
    [StringLength(12)]
    [Unicode(false)]
    public string? VendDesign3 { get; set; }

    [Column("required", TypeName = "decimal(18, 0)")]
    public decimal? Required { get; set; }

    [Column("uom1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Uom1 { get; set; }

    [Column("subdivision")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Subdivision { get; set; }

    [Column("type")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Type { get; set; }

    [Column("sizeCat")]
    [StringLength(20)]
    [Unicode(false)]
    public string SizeCat { get; set; } = null!;

    [Column("descript")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Descript { get; set; }

    [Column("category")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Category { get; set; }

    [Column("vendor1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vendor1 { get; set; }

    [Column("vendorPart1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorPart1 { get; set; }

    [Column("vendor2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vendor2 { get; set; }

    [Column("vendorPart2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorPart2 { get; set; }

    [Column("vendor3")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vendor3 { get; set; }

    [Column("vendorPart3")]
    [StringLength(20)]
    [Unicode(false)]
    public string? VendorPart3 { get; set; }

    [Column("uom2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Uom2 { get; set; }

    [Column("uom3")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Uom3 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? UpdateUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdateTime { get; set; }

    [Column("impCat")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ImpCat { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    public string? Memo { get; set; }

    [Column("ldp", TypeName = "money")]
    public decimal? Ldp { get; set; }

    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Customer { get; set; }

    [Column("fabricType")]
    [StringLength(20)]
    [Unicode(false)]
    public string? FabricType { get; set; }

    [Column("reserve", TypeName = "decimal(18, 0)")]
    public decimal? Reserve { get; set; }

    [Column("reOrderLevel", TypeName = "decimal(18, 0)")]
    public decimal? ReOrderLevel { get; set; }

    [Column("lstCost", TypeName = "money")]
    public decimal? LstCost { get; set; }

    [Column("currency1")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Currency1 { get; set; }

    [Column("currency2")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Currency2 { get; set; }

    [Column("currency3")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Currency3 { get; set; }

    [Column("rawMatType")]
    [StringLength(20)]
    [Unicode(false)]
    public string? RawMatType { get; set; }

    [Column("asRaw")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AsRaw { get; set; }

    [Column("id")]
    public int Id { get; set; }

    [Column("defaultBomCost", TypeName = "money")]
    public decimal? DefaultBomCost { get; set; }

    [Column("noneInventory")]
    [StringLength(1)]
    [Unicode(false)]
    public string? NoneInventory { get; set; }

    [Column("weight", TypeName = "decimal(18, 2)")]
    public decimal? Weight { get; set; }

    [Column("sgtRetailPrice", TypeName = "money")]
    public decimal? SgtRetailPrice { get; set; }

    [Column("originalProjection")]
    public int? OriginalProjection { get; set; }

    [Column("cost3", TypeName = "money")]
    public decimal? Cost3 { get; set; }

    [Column("uom")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Uom { get; set; }

    [Column("lowestno")]
    public short? Lowestno { get; set; }

    [Column("bomcost2", TypeName = "money")]
    public decimal? Bomcost2 { get; set; }

    [Column("bomcost3", TypeName = "money")]
    public decimal? Bomcost3 { get; set; }

    [Column("bomcost4", TypeName = "money")]
    public decimal? Bomcost4 { get; set; }

    [Column("bomcost5", TypeName = "money")]
    public decimal? Bomcost5 { get; set; }

    [Column("alloc1", TypeName = "decimal(38, 2)")]
    public decimal? Alloc1 { get; set; }

    [Column("alloc2", TypeName = "decimal(38, 2)")]
    public decimal? Alloc2 { get; set; }

    [Column("alloc3", TypeName = "decimal(38, 2)")]
    public decimal? Alloc3 { get; set; }

    [Column("alloc4", TypeName = "decimal(38, 2)")]
    public decimal? Alloc4 { get; set; }

    [Column("alloc5", TypeName = "decimal(38, 2)")]
    public decimal? Alloc5 { get; set; }

    [Column("alloc6", TypeName = "decimal(38, 2)")]
    public decimal? Alloc6 { get; set; }

    [Column("alloc7", TypeName = "decimal(38, 2)")]
    public decimal? Alloc7 { get; set; }

    [Column("alloc8", TypeName = "decimal(38, 2)")]
    public decimal? Alloc8 { get; set; }

    [Column("alloc9", TypeName = "decimal(38, 2)")]
    public decimal? Alloc9 { get; set; }

    [Column("alloc10", TypeName = "decimal(38, 2)")]
    public decimal? Alloc10 { get; set; }

    [Column("alloc11", TypeName = "decimal(38, 2)")]
    public decimal? Alloc11 { get; set; }

    [Column("alloc12", TypeName = "decimal(38, 2)")]
    public decimal? Alloc12 { get; set; }

    [Column("alloc13", TypeName = "decimal(38, 2)")]
    public decimal? Alloc13 { get; set; }

    [Column("alloc14", TypeName = "decimal(38, 2)")]
    public decimal? Alloc14 { get; set; }

    [Column("alloc15", TypeName = "decimal(38, 2)")]
    public decimal? Alloc15 { get; set; }

    [Column("allocs", TypeName = "decimal(38, 2)")]
    public decimal? Allocs { get; set; }

    [Column("pick1", TypeName = "decimal(38, 2)")]
    public decimal? Pick1 { get; set; }

    [Column("pick2", TypeName = "decimal(38, 2)")]
    public decimal? Pick2 { get; set; }

    [Column("pick3", TypeName = "decimal(38, 2)")]
    public decimal? Pick3 { get; set; }

    [Column("pick4", TypeName = "decimal(38, 2)")]
    public decimal? Pick4 { get; set; }

    [Column("pick5", TypeName = "decimal(38, 2)")]
    public decimal? Pick5 { get; set; }

    [Column("pick6", TypeName = "decimal(38, 2)")]
    public decimal? Pick6 { get; set; }

    [Column("pick7", TypeName = "decimal(38, 2)")]
    public decimal? Pick7 { get; set; }

    [Column("pick8", TypeName = "decimal(38, 2)")]
    public decimal? Pick8 { get; set; }

    [Column("pick9", TypeName = "decimal(38, 2)")]
    public decimal? Pick9 { get; set; }

    [Column("pick10", TypeName = "decimal(38, 2)")]
    public decimal? Pick10 { get; set; }

    [Column("pick11", TypeName = "decimal(38, 2)")]
    public decimal? Pick11 { get; set; }

    [Column("pick12", TypeName = "decimal(38, 2)")]
    public decimal? Pick12 { get; set; }

    [Column("pick13", TypeName = "decimal(38, 2)")]
    public decimal? Pick13 { get; set; }

    [Column("pick14", TypeName = "decimal(38, 2)")]
    public decimal? Pick14 { get; set; }

    [Column("pick15", TypeName = "decimal(38, 2)")]
    public decimal? Pick15 { get; set; }

    [Column("picks", TypeName = "decimal(38, 2)")]
    public decimal? Picks { get; set; }

    [Column("ship1", TypeName = "decimal(38, 2)")]
    public decimal? Ship1 { get; set; }

    [Column("ship2", TypeName = "decimal(38, 2)")]
    public decimal? Ship2 { get; set; }

    [Column("ship3", TypeName = "decimal(38, 2)")]
    public decimal? Ship3 { get; set; }

    [Column("ship4", TypeName = "decimal(38, 2)")]
    public decimal? Ship4 { get; set; }

    [Column("ship5", TypeName = "decimal(38, 2)")]
    public decimal? Ship5 { get; set; }

    [Column("ship6", TypeName = "decimal(38, 2)")]
    public decimal? Ship6 { get; set; }

    [Column("ship7", TypeName = "decimal(38, 2)")]
    public decimal? Ship7 { get; set; }

    [Column("ship8", TypeName = "decimal(38, 2)")]
    public decimal? Ship8 { get; set; }

    [Column("ship9", TypeName = "decimal(38, 2)")]
    public decimal? Ship9 { get; set; }

    [Column("ship10", TypeName = "decimal(38, 2)")]
    public decimal? Ship10 { get; set; }

    [Column("ship11", TypeName = "decimal(38, 2)")]
    public decimal? Ship11 { get; set; }

    [Column("ship12", TypeName = "decimal(38, 2)")]
    public decimal? Ship12 { get; set; }

    [Column("ship13", TypeName = "decimal(38, 2)")]
    public decimal? Ship13 { get; set; }

    [Column("ship14", TypeName = "decimal(38, 2)")]
    public decimal? Ship14 { get; set; }

    [Column("ship15", TypeName = "decimal(38, 2)")]
    public decimal? Ship15 { get; set; }

    [Column("ships", TypeName = "decimal(38, 2)")]
    public decimal? Ships { get; set; }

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

    [Column("body")]
    [StringLength(2)]
    [Unicode(false)]
    public string? Body { get; set; }

    [Column("bundle")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Bundle { get; set; }

    [Column("pack_chk")]
    [StringLength(2)]
    [Unicode(false)]
    public string? PackChk { get; set; }

    [Column("sub_style")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SubStyle { get; set; }

    [Column("pack_sizecat")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PackSizecat { get; set; }

    [Column("sub_color")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SubColor { get; set; }

    [Column(TypeName = "money")]
    public decimal? BomCost1 { get; set; }

    [Column("processtype")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Processtype { get; set; }

    [Column("webUpload")]
    public int? WebUpload { get; set; }

    [Column("qb_tranfer")]
    [StringLength(2)]
    [Unicode(false)]
    public string? QbTranfer { get; set; }

    [Column("designer")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Designer { get; set; }

    [Column("Def_BoxType")]
    [StringLength(10)]
    [Unicode(false)]
    public string? DefBoxType { get; set; }

    [Column("Def_QtyPerBox", TypeName = "decimal(38, 2)")]
    public decimal? DefQtyPerBox { get; set; }

    [Column(TypeName = "decimal(38, 2)")]
    public decimal? QtyPerBag { get; set; }

    [Column("Inv_QtyPerBox", TypeName = "decimal(38, 2)")]
    public decimal? InvQtyPerBox { get; set; }

    [Column("po_memo")]
    [StringLength(4000)]
    public string? PoMemo { get; set; }

    [Column("Small_BoxType")]
    [StringLength(10)]
    [Unicode(false)]
    public string? SmallBoxType { get; set; }

    [Column("Small_QtyPerBox", TypeName = "decimal(38, 2)")]
    public decimal? SmallQtyPerBox { get; set; }

    [Column("hs_tariffno")]
    [StringLength(20)]
    [Unicode(false)]
    public string? HsTariffno { get; set; }

    [Column("min_order_qty", TypeName = "decimal(38, 2)")]
    public decimal? MinOrderQty { get; set; }

    [Column("userdate", TypeName = "datetime")]
    public DateTime? Userdate { get; set; }

    [Column("binlocation")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Binlocation { get; set; }

    [Column("allowancerate", TypeName = "decimal(18, 4)")]
    public decimal? Allowancerate { get; set; }

    [Column("coo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Coo { get; set; }

    [Column("cimemo")]
    [Unicode(false)]
    public string? Cimemo { get; set; }

    [Column("account")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Account { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("web_pic")]
    [StringLength(50)]
    [Unicode(false)]
    public string? WebPic { get; set; }

    [Column("subcategory")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Subcategory { get; set; }

    [Column("reference1")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Reference1 { get; set; }

    [Column("reference2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Reference2 { get; set; }

    [Column("ignore_price_rule")]
    [StringLength(1)]
    [Unicode(false)]
    public string? IgnorePriceRule { get; set; }

    [Column("do_not_allocate")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DoNotAllocate { get; set; }

    [Column("do_not_pick")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DoNotPick { get; set; }

    [Column("do_not_scanpack")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DoNotScanpack { get; set; }

    [Column("do_not_invoice")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DoNotInvoice { get; set; }

    [Column("cost_cur_cs", TypeName = "money")]
    public decimal? CostCurCs { get; set; }

    [Column("price_ddp", TypeName = "money")]
    public decimal? PriceDdp { get; set; }

    [Column("nafta")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Nafta { get; set; }

    [Column("send_846_file")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Send846File { get; set; }

    [Column("price_fob", TypeName = "money")]
    public decimal? PriceFob { get; set; }

    [Column("startSellDate", TypeName = "datetime")]
    public DateTime? StartSellDate { get; set; }

    [Column("binlocation2")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Binlocation2 { get; set; }

    [Column("user5")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User5 { get; set; }

    [Column("user6")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User6 { get; set; }

    [Column("user7")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User7 { get; set; }

    [Column("user8")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User8 { get; set; }

    [Column("user9")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User9 { get; set; }

    [Column("ticket_msrp", TypeName = "money")]
    public decimal? TicketMsrp { get; set; }

    [Column("user16")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User16 { get; set; }

    [Column("user17")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User17 { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }

    //[ForeignKey("StyleColorSizeCat")]
    //[InverseProperty("StyleColorSizeCat")]
    public virtual Size? Size { get; set; }
}
