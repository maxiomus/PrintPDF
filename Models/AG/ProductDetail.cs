using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ProductDetail
{
    public int Id { get; set; }

    public int StyleId { get; set; }

    public string Style { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string? Description { get; set; }

    public string? Description1 { get; set; }

    public string? CategoryCode { get; set; }

    public string? ColorCode { get; set; }

    public string? SizeCode { get; set; }

    public string? Title { get; set; }

    public string? Sku { get; set; }

    public string? Upc { get; set; }

    public string? LongDescription { get; set; }

    public string? LongDescription1 { get; set; }

    public string? Feature1 { get; set; }

    public string? Feature2 { get; set; }

    public string? Feature3 { get; set; }

    public string? Feature4 { get; set; }

    public string? Feature5 { get; set; }

    public string? MaterialCode { get; set; }

    public string? Dimensions { get; set; }

    public string? Care { get; set; }

    public string? Legal { get; set; }

    public string? Prop65 { get; set; }

    public string? Warranty { get; set; }

    public string? Origin { get; set; }

    public decimal? Msrp { get; set; }

    public string? Keywords { get; set; }

    public string? TaxCode { get; set; }

    public string? SpecialSize { get; set; }

    public string? AgeGroup { get; set; }

    public string? WaistFit { get; set; }

    public string? FitType { get; set; }

    public string? WashType { get; set; }

    public string? ProductStyle { get; set; }

    public string? LengthType { get; set; }

    public string? SleeveLength { get; set; }

    public string? Neckline { get; set; }

    public string? WaistSize { get; set; }

    public double? Weight { get; set; }

    public string? ChestSize { get; set; }

    public string? ClosureType { get; set; }

    public string? LegStyle { get; set; }

    public string? Pattern { get; set; }

    public string? Occasion { get; set; }

    public string? BodyType { get; set; }

    public string? BeltType { get; set; }

    public string? CollarType { get; set; }

    public string? Pocket { get; set; }

    public string? Theme { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateTime { get; set; }
}
