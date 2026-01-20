using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class MiraklReturn
{
    public int Id { get; set; }

    public Guid MsgId { get; set; }

    public string Store { get; set; } = null!;

    public string MiraklOrderNo { get; set; } = null!;

    public string TrackingNo { get; set; } = null!;

    public string OrderLines { get; set; } = null!;

    public string Upcs { get; set; } = null!;

    public string Quantities { get; set; } = null!;

    public DateTime DateCreated { get; set; }

    public DateTime? DateUpdated { get; set; }

    public DateTime SinceOn { get; set; }
}
