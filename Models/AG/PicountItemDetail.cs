using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class PicountItemDetail
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public string? Upcno { get; set; }

    public string? Unit { get; set; }

    public int? Qty { get; set; }

    public string? Size { get; set; }

    public virtual PicountItem Inventory { get; set; } = null!;
}
