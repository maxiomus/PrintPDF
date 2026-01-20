using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class CollectionUpdate
{
    public int Cid { get; set; }

    public string Id { get; set; } = null!;

    public string? Handle { get; set; }

    public string? Title { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? BodyHtml { get; set; }

    public DateTime? PublishedAt { get; set; }

    public string? SortOrder { get; set; }

    public string? TemplateSuffix { get; set; }
}
