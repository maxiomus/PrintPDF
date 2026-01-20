using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class AppState
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }

    public DateTime? UpdateOn { get; set; }
}
