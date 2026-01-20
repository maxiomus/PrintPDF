using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ColorMapping
{
    public int Id { get; set; }

    public string? Color { get; set; }

    public string? Customer { get; set; }

    public string? CustomerColor { get; set; }
}
