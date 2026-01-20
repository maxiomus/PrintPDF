using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class UserOption
{
    public int Id { get; set; }

    public string? UserName { get; set; }

    public string? Category { get; set; }

    public string? DataValue { get; set; }

    public string? Description { get; set; }
}
