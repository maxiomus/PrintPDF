using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class ReverseDelivery
{
    public int Rid { get; set; }

    public string Id { get; set; } = null!;

    public string? Gid { get; set; }

    public string? OrderId { get; set; }

    public string? ReturnId { get; set; }

    public string? CarrierName { get; set; }

    public string? TrackingNumber { get; set; }

    public string? TrackingUrl { get; set; }

    public string? PublicFileUrl { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
