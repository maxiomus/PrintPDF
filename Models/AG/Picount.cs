using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class Picount
{
    public int Pino { get; set; }

    public string? Status { get; set; }

    public DateTime? Pidate { get; set; }

    public string? Ref { get; set; }

    public string? Memo { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateTime { get; set; }

    public string? Warehouse { get; set; }

    public string? TagNumber { get; set; }

    public string? Pireason { get; set; }

    public bool? Picomplete { get; set; }

    public int? PicompleteNo { get; set; }

    public virtual ICollection<PicountItem> PicountItems { get; set; } = new List<PicountItem>();
}
