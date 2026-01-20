using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class UserRole
{
    public int UserId { get; set; }

    public string RoleId { get; set; } = null!;
}
