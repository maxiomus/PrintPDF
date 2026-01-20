using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class TokenInfo
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string RefreshToken { get; set; } = null!;

    public DateTime ExpiredAt { get; set; }
}
