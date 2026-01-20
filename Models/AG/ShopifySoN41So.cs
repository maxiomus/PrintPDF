using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ShopifySoN41So
{
    public int Id { get; set; }

    public int N41SoNo { get; set; }

    public double ShopifyId { get; set; }

    public string? N41SoType { get; set; }

    public string? CancelReason { get; set; }

    public string? ShopifyAppId { get; set; }

    public string? MarketPlaceName { get; set; }

    public string? FinancialStatus { get; set; }

    public string? FulfillmentStatus { get; set; }

    public string? TrackingNo { get; set; }
}
