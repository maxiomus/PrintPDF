using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class AutoJob
{
    public int Id { get; set; }

    public string JobId { get; set; } = null!;

    public string JobType { get; set; } = null!;

    public int ProcessId { get; set; }

    public string? ProcessType { get; set; }

    public DateTime RunTime { get; set; }
}
