using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

[Table("NVLT_pickH")]
[Index("Rowguid", Name = "MSmerge_index_601105232", IsUnique = true)]
public partial class PickH
{
    public PickH()
    { 
        this.PickDs = new HashSet<PickD>();
    }

    [Key]
    [Column("pickno")]
    public int Pickno { get; set; }

    [Column("pickDate", TypeName = "datetime")]
    public DateTime? PickDate { get; set; }

    [Column("sono")]
    public int? Sono { get; set; }

    [Column("memo")]
    [StringLength(4000)]
    [Unicode(false)]
    public string? Memo { get; set; }

    [Column("houseMemo")]
    [StringLength(4000)]
    [Unicode(false)]
    public string? HouseMemo { get; set; }

    [Column("status")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("createUser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CreateUser { get; set; }

    [Column("createdate", TypeName = "datetime")]
    public DateTime? Createdate { get; set; }

    [Column("updateUser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UpdateUser { get; set; }

    [Column("updatedate", TypeName = "datetime")]
    public DateTime? Updatedate { get; set; }

    [Column("canceldate", TypeName = "datetime")]
    public DateTime? Canceldate { get; set; }

    [Column("warehouse")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Warehouse { get; set; }

    [Column("user1")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User1 { get; set; }

    [Column("user2")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User2 { get; set; }

    [Column("user3")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User3 { get; set; }

    [Column("user4")]
    [StringLength(50)]
    [Unicode(false)]
    public string? User4 { get; set; }

    [Column("userf_date", TypeName = "datetime")]
    public DateTime? UserfDate { get; set; }

    [Column("bolno")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Bolno { get; set; }

    [Column("printcount")]
    public int? Printcount { get; set; }

    [Column("lastPrintDate", TypeName = "datetime")]
    public DateTime? LastPrintDate { get; set; }

    [Column("batchNo")]
    public int? BatchNo { get; set; }

    [Column("batchdate", TypeName = "datetime")]
    public DateTime? Batchdate { get; set; }

    [Column("batch_desc")]
    [StringLength(100)]
    [Unicode(false)]
    public string? BatchDesc { get; set; }

    [Column("freight", TypeName = "money")]
    public decimal? Freight { get; set; }

    [Column("lastprintuser")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Lastprintuser { get; set; }

    [Column("webPreAuthStatus")]
    [StringLength(1)]
    [Unicode(false)]
    public string? WebPreAuthStatus { get; set; }

    [Column("rowguid")]
    public Guid Rowguid { get; set; }

    [Column("batchprintcount")]
    public int? Batchprintcount { get; set; }

    //[ForeignKey("PickDs")]
    //[InverseProperty("PickDs")]
    public virtual ICollection<PickD>? PickDs { get; set; }
}
