using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class User
{
    public int Id { get; set; }

    public string NvltUser { get; set; } = null!;

    public string? Password { get; set; }

    public string? Name { get; set; }

    public string? Descript { get; set; }

    public string? SecurityKey { get; set; }

    public string? UserGroup { get; set; }

    public string? UserType { get; set; }

    public string? Salesrep { get; set; }

    public string? SrGroup { get; set; }

    public string? Division { get; set; }

    public string? SrManager { get; set; }

    public string? Active { get; set; }

    public string? SecurityLevel { get; set; }

    public string? ViewCost { get; set; }

    public string? ConfirmScanPack { get; set; }

    public string? PricelevelFrom { get; set; }

    public string? PricelevelTo { get; set; }

    public string? Scanpackpassword { get; set; }

    public string? UploadDirectory { get; set; }

    public string? Theme { get; set; }

    public string? DefWh { get; set; }

    public string? Ipoduser { get; set; }

    public string? PrinterShippingLabel { get; set; }

    public string? PrinterCcreceipt { get; set; }

    public string? Email { get; set; }

    public string? DefEmailAccntname { get; set; }

    public int? LoginFailCount { get; set; }

    public string? IsLock { get; set; }

    public DateTime? LatestTryLoginDate { get; set; }

    public int? LockCount { get; set; }
}
