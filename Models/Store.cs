using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[PrimaryKey("Customer", "Code")]
[Table("NVLT_store")]
[Index("Rowguid", Name = "MSmerge_index_961490554", IsUnique = true)]
public partial class Store
{
    [Key]
    [Column("customer")]
    [StringLength(20)]
    [Unicode(false)]
    public string Customer { get; set; } = null!;

    [Key]
    [Column("code")]
    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [Column("name")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("addr1")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Addr1 { get; set; }

    [Column("addr2")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Addr2 { get; set; }

    [Column("city")]
    [StringLength(50)]
    [Unicode(false)]
    public string? City { get; set; }

    [Column("state")]
    [StringLength(10)]
    [Unicode(false)]
    public string? State { get; set; }

    [Column("zip")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Zip { get; set; }

    [Column("country")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Country { get; set; }

    [Column("phone1")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Phone1 { get; set; }

    [Column("fax1")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Fax1 { get; set; }

    [Column("dept")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Dept { get; set; }

    [Column("dc")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Dc { get; set; }

    [Column("ediStore")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EdiStore { get; set; }

    [Column("priority")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Priority { get; set; }

    [Column("createuser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Createuser { get; set; }

    [Column("createdate", TypeName = "datetime")]
    public DateTime? Createdate { get; set; }

    [Column("username")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Username { get; set; }

    [Column("usertime", TypeName = "datetime")]
    public DateTime? Usertime { get; set; }

    [Column("inactive")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Inactive { get; set; }

    [Column("customer_owning")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CustomerOwning { get; set; }

    [Column("shipvia")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Shipvia { get; set; }

    [Column("acct_no")]
    [StringLength(30)]
    [Unicode(false)]
    public string? AcctNo { get; set; }

    [Column("latitude")]
    public float? Latitude { get; set; }

    [Column("longitude")]
    public float? Longitude { get; set; }

    [Column("dropship")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Dropship { get; set; }

    [Column("contact")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Contact { get; set; }

    [Column("email")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("addr_resident")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AddrResident { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }
}
