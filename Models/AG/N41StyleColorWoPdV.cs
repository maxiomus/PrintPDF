using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class N41StyleColorWoPdV
{
    public int Id { get; set; }

    public string Style { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string? Status { get; set; }

    public string? Descript { get; set; }

    public string? Division { get; set; }

    public string? Category { get; set; }

    public string? Season { get; set; }

    public decimal? Ohs { get; set; }
}
