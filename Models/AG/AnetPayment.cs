using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class AnetPayment
{
    public string Id { get; set; } = null!;

    public string ProfileId { get; set; } = null!;

    public string? CustomerId { get; set; }

    public string? CardCode { get; set; }

    public bool? DefaultPayment { get; set; }
}
