using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class MiraklReturnItem
{
    public int Id { get; set; }

    public int MrId { get; set; }

    public string? OrderLine { get; set; }

    public string? Upc { get; set; }

    public int? Qty { get; set; }
}
