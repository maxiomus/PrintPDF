using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class MarketsProperty
{
    public int Id { get; set; }

    public string MarketName { get; set; } = null!;

    public string PropertyType { get; set; } = null!;

    public string? PropertyValue { get; set; }
}
