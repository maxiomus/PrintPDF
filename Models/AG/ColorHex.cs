using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ColorHex
{
    public int Id { get; set; }

    public string Color { get; set; } = null!;

    public string Hex { get; set; } = null!;
}
