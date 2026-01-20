using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class CustomerColor
{
    public int Id { get; set; }

    public string? Customer { get; set; }

    public string? Color { get; set; }

    public string? Nrf { get; set; }
}
