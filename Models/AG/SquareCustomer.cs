using System;
using System.Collections.Generic;

namespace PrintPDF.Models.AG;

public partial class SquareCustomer
{
    public string Id { get; set; } = null!;

    public string ReferenceId { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? GivenName { get; set; }

    public string? FamilyName { get; set; }

    public string? CompanyName { get; set; }

    public string? Nickname { get; set; }

    public string? EmailAddress { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Note { get; set; }

    public string? Birthday { get; set; }

    public string? TaxIds { get; set; }

    public string? CreationSource { get; set; }
}
