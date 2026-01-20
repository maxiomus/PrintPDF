using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ShopifyShipCode
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string ShipperCode { get; set; } = null!;

    public string? OrderType { get; set; }
}
