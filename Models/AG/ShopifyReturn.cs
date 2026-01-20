using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ShopifyReturn
{
    public int Id { get; set; }

    public string ReturnId { get; set; } = null!;

    public string? Gid { get; set; }

    public string? Status { get; set; }

    public string? OrderId { get; set; }

    public string? Name { get; set; }

    public string? ReturnLineItemId { get; set; }

    public int? Quantity { get; set; }

    public string? ReturnReason { get; set; }

    public string? ReturnReasonNote { get; set; }

    public string? CustomerNote { get; set; }

    public decimal? RestockingFee { get; set; }

    public decimal? ReturnShippingFee { get; set; }

    public decimal? LineItemPrice { get; set; }

    public string? LineItemSku { get; set; }

    public string? LineItemBarcode { get; set; }

    public string? DeclineNote { get; set; }

    public string? DeclineReason { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public decimal? LineItemDiscount { get; set; }
}
