using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class AnetCustomer
{
    public string Id { get; set; } = null!;

    public string ProfileId { get; set; } = null!;

    public string? Description { get; set; }

    public string? Email { get; set; }
}
