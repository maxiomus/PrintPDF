using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ProductDetailPhoto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Position { get; set; }

    public string Name { get; set; } = null!;

    public string? Style { get; set; }

    public string? Color { get; set; }

    public string? Tag { get; set; }

    public string? UserId { get; set; }

    public DateTime? UpdateTime { get; set; }
}
