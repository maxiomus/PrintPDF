using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PrintPDF.Models.AG;

namespace PrintPDF.Models.Contexts;

public partial class AGEntities : DbContext
{
    private readonly IConfiguration _configuration;
    public AGEntities()
    {
    }

    public AGEntities(DbContextOptions<AGEntities> options, IConfiguration configuration)
        : base(options)
    {
        _configuration = configuration;
    }

    public virtual DbSet<AnetCustomer> AnetCustomers { get; set; }

    public virtual DbSet<AnetPayment> AnetPayments { get; set; }

    public virtual DbSet<AnetTransaction> AnetTransactions { get; set; }

    public virtual DbSet<AppState> AppStates { get; set; }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<AutoJob> AutoJobs { get; set; }

    public virtual DbSet<CollectionUpdate> CollectionUpdates { get; set; }

    public virtual DbSet<ColorHex> ColorHexes { get; set; }

    public virtual DbSet<ColorMapping> ColorMappings { get; set; }

    public virtual DbSet<CreditMemo> CreditMemos { get; set; }

    public virtual DbSet<CreditMemoDetailV> CreditMemoDetailVs { get; set; }

    public virtual DbSet<CreditMemoItem> CreditMemoItems { get; set; }

    public virtual DbSet<CustomerColor> CustomerColors { get; set; }

    public virtual DbSet<MarketsProperty> MarketsProperties { get; set; }

    public virtual DbSet<MiraklReturn> MiraklReturns { get; set; }

    public virtual DbSet<MiraklReturnItem> MiraklReturnItems { get; set; }

    public virtual DbSet<N41InvoiceByReverse> N41InvoiceByReverses { get; set; }

    public virtual DbSet<N41InvoiceDetailV> N41InvoiceDetailVs { get; set; }

    public virtual DbSet<N41StyleColorWoPdV> N41StyleColorWoPdVs { get; set; }

    public virtual DbSet<Picount> Picounts { get; set; }

    public virtual DbSet<PicountItem> PicountItems { get; set; }

    public virtual DbSet<PicountItemDetail> PicountItemDetails { get; set; }

    public virtual DbSet<PicountItemMobileV> PicountItemMobileVs { get; set; }

    public virtual DbSet<PicountItemV> PicountItemVs { get; set; }

    public virtual DbSet<PicountV> PicountVs { get; set; }

    public virtual DbSet<ProductDetail> ProductDetails { get; set; }

    public virtual DbSet<ProductDetailPhoto> ProductDetailPhotos { get; set; }

    public virtual DbSet<ProductDetailV> ProductDetailVs { get; set; }

    public virtual DbSet<ReverseDelivery> ReverseDeliveries { get; set; }

    public virtual DbSet<ShopifyReturn> ShopifyReturns { get; set; }

    public virtual DbSet<ShopifyShipCode> ShopifyShipCodes { get; set; }

    public virtual DbSet<ShopifySoN41So> ShopifySoN41Sos { get; set; }

    public virtual DbSet<SquareCustomer> SquareCustomers { get; set; }

    public virtual DbSet<StyleD> StyleDs { get; set; }

    public virtual DbSet<Temp> Temps { get; set; }

    public virtual DbSet<TokenInfo> TokenInfos { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserOption> UserOptions { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if(!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("AGConnectionString"));
        }
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnetCustomer>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.ProfileId });

            entity.ToTable("AnetCustomer");

            entity.Property(e => e.Id)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("id");
            entity.Property(e => e.ProfileId)
                .HasMaxLength(16)
                .IsFixedLength()
                .HasColumnName("profile_id");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Email)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("email");
        });

        modelBuilder.Entity<AnetPayment>(entity =>
        {
            entity.ToTable("AnetPayment");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("id");
            entity.Property(e => e.CardCode)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("cardCode");
            entity.Property(e => e.CustomerId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("customer_id");
            entity.Property(e => e.DefaultPayment).HasColumnName("defaultPayment");
            entity.Property(e => e.ProfileId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("profile_id");
        });

        modelBuilder.Entity<AnetTransaction>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AnetTransaction");

            entity.Property(e => e.AccountNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("accountNumber");
            entity.Property(e => e.AccountType)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("accountType");
            entity.Property(e => e.Amount)
                .HasColumnType("money")
                .HasColumnName("amount");
            entity.Property(e => e.AuthCode)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("authCode");
            entity.Property(e => e.Avsresponse)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("AVSResponse");
            entity.Property(e => e.CardCodeResponse)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("cardCodeResponse");
            entity.Property(e => e.Cavvresponse)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("CAVVResponse");
            entity.Property(e => e.Customer)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("firstName");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lastName");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ResponseCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("responseCode");
            entity.Property(e => e.ResponseReasonCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("responseReasonCode");
            entity.Property(e => e.ResponseReasonDesc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("responseReasonDesc");
            entity.Property(e => e.SubmitTimeLocal)
                .HasColumnType("datetime")
                .HasColumnName("submitTimeLocal");
            entity.Property(e => e.SubmitTimeUtc)
                .HasColumnType("datetime")
                .HasColumnName("submitTimeUTC");
            entity.Property(e => e.TransId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("transId");
            entity.Property(e => e.TransactionStatus)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("transactionStatus");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("transactionType");
        });

        modelBuilder.Entity<AppState>(entity =>
        {
            entity.ToTable("AppState");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.UpdateOn)
                .HasColumnType("datetime")
                .HasColumnName("updateOn");
            entity.Property(e => e.UserId)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("userId");
            entity.Property(e => e.Value)
                .IsUnicode(false)
                .HasColumnName("value");
        });

        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AutoJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AutoJob_1");

            entity.ToTable("AutoJob");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.JobId)
                .HasMaxLength(36)
                .IsUnicode(false);
            entity.Property(e => e.JobType).HasMaxLength(64);
            entity.Property(e => e.ProcessType).HasMaxLength(16);
            entity.Property(e => e.RunTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CollectionUpdate>(entity =>
        {
            entity.HasKey(e => e.Cid);

            entity.ToTable("Collection_Update");

            entity.Property(e => e.Cid).HasColumnName("cid");
            entity.Property(e => e.BodyHtml).HasColumnName("body_html");
            entity.Property(e => e.Handle)
                .HasMaxLength(50)
                .HasColumnName("handle");
            entity.Property(e => e.Id)
                .HasMaxLength(16)
                .HasColumnName("id");
            entity.Property(e => e.PublishedAt)
                .HasColumnType("datetime")
                .HasColumnName("published_at");
            entity.Property(e => e.SortOrder)
                .HasMaxLength(50)
                .HasColumnName("sort_order");
            entity.Property(e => e.TemplateSuffix)
                .HasMaxLength(50)
                .HasColumnName("template_suffix");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<ColorHex>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ColorHex");

            entity.Property(e => e.Color)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.Hex)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("hex");
            entity.Property(e => e.Id).HasColumnName("id");
        });

        modelBuilder.Entity<ColorMapping>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Color)
                .HasMaxLength(255)
                .HasColumnName("color");
            entity.Property(e => e.Customer)
                .HasMaxLength(64)
                .HasColumnName("customer");
            entity.Property(e => e.CustomerColor)
                .HasMaxLength(255)
                .HasColumnName("customerColor");
            entity.Property(e => e.Id).HasColumnName("id");
        });

        modelBuilder.Entity<CreditMemo>(entity =>
        {
            entity.HasKey(e => e.Cmno);

            entity.ToTable("CreditMemo");

            entity.Property(e => e.Cmno).HasColumnName("cmno");
            entity.Property(e => e.Account)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BillTo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("billTo");
            entity.Property(e => e.Bol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("bol");
            entity.Property(e => e.BoxCount).HasColumnName("boxCount");
            entity.Property(e => e.CancelDate)
                .HasColumnType("datetime")
                .HasColumnName("cancelDate");
            entity.Property(e => e.CbDateTransmitted)
                .HasColumnType("datetime")
                .HasColumnName("CB_DateTransmitted");
            entity.Property(e => e.CbSentYn).HasColumnName("CB_SentYN");
            entity.Property(e => e.CitAppCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cit_app_code");
            entity.Property(e => e.CitRef)
                .HasMaxLength(22)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cit_ref");
            entity.Property(e => e.CitSent)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CIT_Sent");
            entity.Property(e => e.CitSentDate)
                .HasColumnType("datetime")
                .HasColumnName("CIT_Sent_date");
            entity.Property(e => e.Comm1paid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("comm1paid");
            entity.Property(e => e.Comm2paid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("comm2paid");
            entity.Property(e => e.CommPaid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("comm_paid");
            entity.Property(e => e.Comrate1)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate1");
            entity.Property(e => e.Comrate2)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate2");
            entity.Property(e => e.Comrate3)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate3");
            entity.Property(e => e.Comrate4)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate4");
            entity.Property(e => e.Comrate5)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate5");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CurrencyAmt)
                .HasColumnType("money")
                .HasColumnName("currency_amt");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.Customer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("customer");
            entity.Property(e => e.Customerpono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("customerpono");
            entity.Property(e => e.Dc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dc");
            entity.Property(e => e.Dept)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dept");
            entity.Property(e => e.Discount)
                .HasColumnType("money")
                .HasColumnName("discount");
            entity.Property(e => e.DiscountRate)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("discountRate");
            entity.Property(e => e.Division)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("division");
            entity.Property(e => e.EdisentDate)
                .HasColumnType("datetime")
                .HasColumnName("EDISentDate");
            entity.Property(e => e.Factor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("factor");
            entity.Property(e => e.FactorBatchno).HasColumnName("factor_batchno");
            entity.Property(e => e.FactorFileCreateDate)
                .HasColumnType("datetime")
                .HasColumnName("factor_file_createDate");
            entity.Property(e => e.FactorFileCreateYn)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("factor_file_createYN");
            entity.Property(e => e.Freight)
                .HasColumnType("money")
                .HasColumnName("freight");
            entity.Property(e => e.Housememo)
                .HasMaxLength(4000)
                .HasColumnName("housememo");
            entity.Property(e => e.InvoiceDate)
                .HasColumnType("datetime")
                .HasColumnName("invoiceDate");
            entity.Property(e => e.LastPrintDate)
                .HasColumnType("datetime")
                .HasColumnName("lastPrintDate");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.Memocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("memocode");
            entity.Property(e => e.Misc)
                .HasColumnType("money")
                .HasColumnName("misc");
            entity.Property(e => e.N41cmno).HasColumnName("n41cmno");
            entity.Property(e => e.OrderNo).HasColumnName("orderNO");
            entity.Property(e => e.Paidamt)
                .HasColumnType("money")
                .HasColumnName("paidamt");
            entity.Property(e => e.PayDiscount)
                .HasColumnType("money")
                .HasColumnName("pay_discount");
            entity.Property(e => e.PayWriteoff)
                .HasColumnType("money")
                .HasColumnName("pay_writeoff");
            entity.Property(e => e.PaymentNo).HasColumnName("paymentNo");
            entity.Property(e => e.Paymentcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("paymentcode");
            entity.Property(e => e.PrintCount).HasColumnName("printCount");
            entity.Property(e => e.QbBatchDate)
                .HasColumnType("datetime")
                .HasColumnName("qb_batch_date");
            entity.Property(e => e.QbBatchNo).HasColumnName("qb_batch_no");
            entity.Property(e => e.QbCmBatchDate)
                .HasColumnType("datetime")
                .HasColumnName("qb_cm_batch_date");
            entity.Property(e => e.QbCmBatchNo).HasColumnName("qb_cm_batch_no");
            entity.Property(e => e.Salesrep1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep1");
            entity.Property(e => e.Salesrep2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep2");
            entity.Property(e => e.Salesrep3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep3");
            entity.Property(e => e.Salesrep4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep4");
            entity.Property(e => e.Salesrep5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep5");
            entity.Property(e => e.ShipTo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("shipTo");
            entity.Property(e => e.ShiptoStore)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("shiptoStore");
            entity.Property(e => e.Shipvia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("shipvia");
            entity.Property(e => e.SoldInvoiceno).HasColumnName("sold_invoiceno");
            entity.Property(e => e.Sosno).HasColumnName("sosno");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.Subtotal)
                .HasColumnType("money")
                .HasColumnName("subtotal");
            entity.Property(e => e.Tax)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("tax");
            entity.Property(e => e.Tax1)
                .HasColumnType("money")
                .HasColumnName("tax1");
            entity.Property(e => e.Tax2)
                .HasColumnType("money")
                .HasColumnName("tax2");
            entity.Property(e => e.Taxcode1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxcode1");
            entity.Property(e => e.Taxcode2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxcode2");
            entity.Property(e => e.Taxrate1)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("taxrate1");
            entity.Property(e => e.Taxrate2)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("taxrate2");
            entity.Property(e => e.Term)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("term");
            entity.Property(e => e.TmpCustomerpono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Tmp_customerpono");
            entity.Property(e => e.Total)
                .HasColumnType("money")
                .HasColumnName("total");
            entity.Property(e => e.User1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user1");
            entity.Property(e => e.User2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user2");
            entity.Property(e => e.User3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user3");
            entity.Property(e => e.User4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user4");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.UserfDate)
                .HasColumnType("datetime")
                .HasColumnName("userf_date");
            entity.Property(e => e.Void)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("void");
            entity.Property(e => e.VoidDate)
                .HasColumnType("datetime")
                .HasColumnName("voidDate");
            entity.Property(e => e.VoidReason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("voidReason");
            entity.Property(e => e.Weight)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("weight");
        });

        modelBuilder.Entity<CreditMemoDetailV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CreditMemoDetail_V");

            entity.Property(e => e.Avgcost)
                .HasColumnType("money")
                .HasColumnName("avgcost");
            entity.Property(e => e.Bundle)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("bundle");
            entity.Property(e => e.BundlePerBox).HasColumnName("bundlePerBox");
            entity.Property(e => e.Cmno).HasColumnName("cmno");
            entity.Property(e => e.Cmreason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cmreason");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Comrate1)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate1");
            entity.Property(e => e.Comrate2)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate2");
            entity.Property(e => e.Damagereason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("damagereason");
            entity.Property(e => e.DeletedInvoiceNo).HasColumnName("deletedInvoiceNo");
            entity.Property(e => e.Descript)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descript");
            entity.Property(e => e.ExtPrice)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("extPrice");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Intlcurrency)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Intlextprice).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.Intlprice).HasColumnType("money");
            entity.Property(e => e.Line).HasColumnName("line");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.NumOfBundle).HasColumnName("numOfBundle");
            entity.Property(e => e.Numbox).HasColumnName("numbox");
            entity.Property(e => e.Ohs)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("ohs");
            entity.Property(e => e.PcsPerBox).HasColumnName("pcsPerBox");
            entity.Property(e => e.PcsPerBundle).HasColumnName("pcsPerBundle");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Price5)
                .HasColumnType("money")
                .HasColumnName("price5");
            entity.Property(e => e.Radid).HasColumnName("radid");
            entity.Property(e => e.Rano).HasColumnName("rano");
            entity.Property(e => e.Salesrep1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep1");
            entity.Property(e => e.Salesrep2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep2");
            entity.Property(e => e.Size1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size1");
            entity.Property(e => e.Size10)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size10");
            entity.Property(e => e.Size11)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size11");
            entity.Property(e => e.Size12)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size12");
            entity.Property(e => e.Size13)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size13");
            entity.Property(e => e.Size14)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size14");
            entity.Property(e => e.Size15)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size15");
            entity.Property(e => e.Size2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size2");
            entity.Property(e => e.Size3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size3");
            entity.Property(e => e.Size4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size4");
            entity.Property(e => e.Size5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size5");
            entity.Property(e => e.Size6)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size6");
            entity.Property(e => e.Size7)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size7");
            entity.Property(e => e.Size8)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size8");
            entity.Property(e => e.Size9)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size9");
            entity.Property(e => e.Sodid).HasColumnName("sodid");
            entity.Property(e => e.SoldInvoiceno).HasColumnName("sold_invoiceno");
            entity.Property(e => e.Sono).HasColumnName("sono");
            entity.Property(e => e.Sosno).HasColumnName("sosno");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
            entity.Property(e => e.StylePrice)
                .HasColumnType("money")
                .HasColumnName("style_price");
            entity.Property(e => e.TaxRate)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("taxRate");
            entity.Property(e => e.Taxable)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxable");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.Totalbun).HasColumnName("totalbun");
            entity.Property(e => e.Unit1)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit1");
            entity.Property(e => e.Unit10)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit10");
            entity.Property(e => e.Unit11)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit11");
            entity.Property(e => e.Unit12)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit12");
            entity.Property(e => e.Unit13)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit13");
            entity.Property(e => e.Unit14)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit14");
            entity.Property(e => e.Unit15)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit15");
            entity.Property(e => e.Unit16)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit16");
            entity.Property(e => e.Unit17)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit17");
            entity.Property(e => e.Unit18)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit18");
            entity.Property(e => e.Unit19)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit19");
            entity.Property(e => e.Unit2)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit2");
            entity.Property(e => e.Unit20)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit20");
            entity.Property(e => e.Unit21)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit21");
            entity.Property(e => e.Unit22)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit22");
            entity.Property(e => e.Unit23)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit23");
            entity.Property(e => e.Unit24)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit24");
            entity.Property(e => e.Unit25)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit25");
            entity.Property(e => e.Unit26)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit26");
            entity.Property(e => e.Unit27)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit27");
            entity.Property(e => e.Unit28)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit28");
            entity.Property(e => e.Unit29)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit29");
            entity.Property(e => e.Unit3)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit3");
            entity.Property(e => e.Unit30)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit30");
            entity.Property(e => e.Unit4)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit4");
            entity.Property(e => e.Unit5)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit5");
            entity.Property(e => e.Unit6)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit6");
            entity.Property(e => e.Unit7)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit7");
            entity.Property(e => e.Unit8)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit8");
            entity.Property(e => e.Unit9)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit9");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.Warehouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("warehouse");
        });

        modelBuilder.Entity<CreditMemoItem>(entity =>
        {
            entity.HasKey(e => new { e.Cmno, e.Id });

            entity.ToTable("CreditMemoItem");

            entity.Property(e => e.Cmno).HasColumnName("cmno");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Avgcost)
                .HasColumnType("money")
                .HasColumnName("avgcost");
            entity.Property(e => e.Bun1).HasColumnName("bun1");
            entity.Property(e => e.Bun10).HasColumnName("bun10");
            entity.Property(e => e.Bun11).HasColumnName("bun11");
            entity.Property(e => e.Bun12).HasColumnName("bun12");
            entity.Property(e => e.Bun13).HasColumnName("bun13");
            entity.Property(e => e.Bun14).HasColumnName("bun14");
            entity.Property(e => e.Bun15).HasColumnName("bun15");
            entity.Property(e => e.Bun2).HasColumnName("bun2");
            entity.Property(e => e.Bun3).HasColumnName("bun3");
            entity.Property(e => e.Bun4).HasColumnName("bun4");
            entity.Property(e => e.Bun5).HasColumnName("bun5");
            entity.Property(e => e.Bun6).HasColumnName("bun6");
            entity.Property(e => e.Bun7).HasColumnName("bun7");
            entity.Property(e => e.Bun8).HasColumnName("bun8");
            entity.Property(e => e.Bun9).HasColumnName("bun9");
            entity.Property(e => e.Bundle)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("bundle");
            entity.Property(e => e.BundlePerBox).HasColumnName("bundlePerBox");
            entity.Property(e => e.Cmreason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cmreason");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Comrate1)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate1");
            entity.Property(e => e.Comrate2)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("comrate2");
            entity.Property(e => e.Damagereason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("damagereason");
            entity.Property(e => e.DeletedInvoiceNo).HasColumnName("deletedInvoiceNo");
            entity.Property(e => e.ExtPrice)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("extPrice");
            entity.Property(e => e.Intlcurrency)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Intlextprice).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.Intlprice).HasColumnType("money");
            entity.Property(e => e.Line).HasColumnName("line");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.NumOfBundle).HasColumnName("numOfBundle");
            entity.Property(e => e.Numbox).HasColumnName("numbox");
            entity.Property(e => e.OriginalTotalUnit)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalTotalUnit");
            entity.Property(e => e.OriginalUnit1)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit1");
            entity.Property(e => e.OriginalUnit10)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit10");
            entity.Property(e => e.OriginalUnit11)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit11");
            entity.Property(e => e.OriginalUnit12)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit12");
            entity.Property(e => e.OriginalUnit13)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit13");
            entity.Property(e => e.OriginalUnit14)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit14");
            entity.Property(e => e.OriginalUnit15)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit15");
            entity.Property(e => e.OriginalUnit2)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit2");
            entity.Property(e => e.OriginalUnit3)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit3");
            entity.Property(e => e.OriginalUnit4)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit4");
            entity.Property(e => e.OriginalUnit5)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit5");
            entity.Property(e => e.OriginalUnit6)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit6");
            entity.Property(e => e.OriginalUnit7)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit7");
            entity.Property(e => e.OriginalUnit8)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit8");
            entity.Property(e => e.OriginalUnit9)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("originalUnit9");
            entity.Property(e => e.PcsPerBox).HasColumnName("pcsPerBox");
            entity.Property(e => e.PcsPerBundle).HasColumnName("pcsPerBundle");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Radid).HasColumnName("radid");
            entity.Property(e => e.Rano).HasColumnName("rano");
            entity.Property(e => e.Salesrep1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep1");
            entity.Property(e => e.Salesrep2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep2");
            entity.Property(e => e.Sodid).HasColumnName("sodid");
            entity.Property(e => e.SoldInvoiceno).HasColumnName("sold_invoiceno");
            entity.Property(e => e.Sono).HasColumnName("sono");
            entity.Property(e => e.Sosno).HasColumnName("sosno");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
            entity.Property(e => e.TaxRate)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("taxRate");
            entity.Property(e => e.Taxable)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxable");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.Totalbun).HasColumnName("totalbun");
            entity.Property(e => e.Unit1)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit1");
            entity.Property(e => e.Unit10)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit10");
            entity.Property(e => e.Unit11)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit11");
            entity.Property(e => e.Unit12)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit12");
            entity.Property(e => e.Unit13)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit13");
            entity.Property(e => e.Unit14)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit14");
            entity.Property(e => e.Unit15)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit15");
            entity.Property(e => e.Unit16)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit16");
            entity.Property(e => e.Unit17)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit17");
            entity.Property(e => e.Unit18)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit18");
            entity.Property(e => e.Unit19)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit19");
            entity.Property(e => e.Unit2)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit2");
            entity.Property(e => e.Unit20)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit20");
            entity.Property(e => e.Unit21)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit21");
            entity.Property(e => e.Unit22)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit22");
            entity.Property(e => e.Unit23)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit23");
            entity.Property(e => e.Unit24)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit24");
            entity.Property(e => e.Unit25)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit25");
            entity.Property(e => e.Unit26)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit26");
            entity.Property(e => e.Unit27)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit27");
            entity.Property(e => e.Unit28)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit28");
            entity.Property(e => e.Unit29)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit29");
            entity.Property(e => e.Unit3)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit3");
            entity.Property(e => e.Unit30)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit30");
            entity.Property(e => e.Unit4)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit4");
            entity.Property(e => e.Unit5)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit5");
            entity.Property(e => e.Unit6)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit6");
            entity.Property(e => e.Unit7)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit7");
            entity.Property(e => e.Unit8)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit8");
            entity.Property(e => e.Unit9)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("unit9");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.Warehouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("warehouse");

            entity.HasOne(d => d.CmnoNavigation).WithMany(p => p.CreditMemoItems)
                .HasForeignKey(d => d.Cmno)
                .HasConstraintName("FK_CreditMemoItem_CreditMemo");
        });

        modelBuilder.Entity<CustomerColor>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Color)
                .HasMaxLength(64)
                .HasColumnName("color");
            entity.Property(e => e.Customer)
                .HasMaxLength(64)
                .HasColumnName("customer");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nrf)
                .HasMaxLength(4)
                .HasColumnName("nrf");
        });

        modelBuilder.Entity<MarketsProperty>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MarketName)
                .HasMaxLength(32)
                .HasColumnName("marketName");
            entity.Property(e => e.PropertyType)
                .HasMaxLength(32)
                .HasColumnName("propertyType");
            entity.Property(e => e.PropertyValue)
                .HasMaxLength(1023)
                .HasColumnName("propertyValue");
        });

        modelBuilder.Entity<MiraklReturn>(entity =>
        {
            entity.ToTable("Mirakl_Returns");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("dateCreated");
            entity.Property(e => e.DateUpdated)
                .HasColumnType("datetime")
                .HasColumnName("dateUpdated");
            entity.Property(e => e.MiraklOrderNo)
                .HasMaxLength(16)
                .HasColumnName("miraklOrderNo");
            entity.Property(e => e.MsgId).HasColumnName("msgId");
            entity.Property(e => e.OrderLines).HasColumnName("orderLines");
            entity.Property(e => e.Quantities)
                .HasMaxLength(256)
                .HasColumnName("quantities");
            entity.Property(e => e.SinceOn)
                .HasColumnType("datetime")
                .HasColumnName("sinceOn");
            entity.Property(e => e.Store)
                .HasMaxLength(8)
                .HasColumnName("store");
            entity.Property(e => e.TrackingNo)
                .HasMaxLength(32)
                .HasColumnName("trackingNo");
            entity.Property(e => e.Upcs).HasColumnName("upcs");
        });

        modelBuilder.Entity<MiraklReturnItem>(entity =>
        {
            entity.ToTable("Mirakl_Return_Items");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MrId).HasColumnName("mrId");
            entity.Property(e => e.OrderLine)
                .HasMaxLength(16)
                .HasColumnName("orderLine");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.Upc)
                .HasMaxLength(16)
                .HasColumnName("upc");
        });

        modelBuilder.Entity<N41InvoiceByReverse>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("N41_Invoice_By_Reverse");

            entity.Property(e => e.Account)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BillTo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("billTo");
            entity.Property(e => e.Bol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("bol");
            entity.Property(e => e.BoxCount).HasColumnName("boxCount");
            entity.Property(e => e.CancelDate)
                .HasColumnType("datetime")
                .HasColumnName("cancelDate");
            entity.Property(e => e.CarrierName)
                .HasMaxLength(8)
                .HasColumnName("carrier_name");
            entity.Property(e => e.CbDateTransmitted)
                .HasColumnType("datetime")
                .HasColumnName("CB_DateTransmitted");
            entity.Property(e => e.CbSentYn).HasColumnName("CB_SentYN");
            entity.Property(e => e.CitAppCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cit_app_code");
            entity.Property(e => e.CitRef)
                .HasMaxLength(22)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cit_ref");
            entity.Property(e => e.CitSent)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CIT_Sent");
            entity.Property(e => e.CitSentDate)
                .HasColumnType("datetime")
                .HasColumnName("CIT_Sent_date");
            entity.Property(e => e.Cmno).HasColumnName("CMNO");
            entity.Property(e => e.Comm1paid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("comm1paid");
            entity.Property(e => e.Comm2paid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("comm2paid");
            entity.Property(e => e.CommPaid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("comm_paid");
            entity.Property(e => e.Comrate1)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate1");
            entity.Property(e => e.Comrate2)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate2");
            entity.Property(e => e.Comrate3)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate3");
            entity.Property(e => e.Comrate4)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate4");
            entity.Property(e => e.Comrate5)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate5");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrencyAmt)
                .HasColumnType("money")
                .HasColumnName("currency_amt");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.Customer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("customer");
            entity.Property(e => e.Customerpono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("customerpono");
            entity.Property(e => e.Dc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dc");
            entity.Property(e => e.Dept)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dept");
            entity.Property(e => e.Discount)
                .HasColumnType("money")
                .HasColumnName("discount");
            entity.Property(e => e.DiscountRate)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("discountRate");
            entity.Property(e => e.Division)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("division");
            entity.Property(e => e.EdisentDate)
                .HasColumnType("datetime")
                .HasColumnName("EDISentDate");
            entity.Property(e => e.Factor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("factor");
            entity.Property(e => e.FactorBatchno).HasColumnName("factor_batchno");
            entity.Property(e => e.FactorFileCreateDate)
                .HasColumnType("datetime")
                .HasColumnName("factor_file_createDate");
            entity.Property(e => e.FactorFileCreateYn)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("factor_file_createYN");
            entity.Property(e => e.Freight)
                .HasColumnType("money")
                .HasColumnName("freight");
            entity.Property(e => e.Housememo)
                .HasMaxLength(4000)
                .HasColumnName("housememo");
            entity.Property(e => e.InvoiceDate)
                .HasColumnType("datetime")
                .HasColumnName("invoiceDate");
            entity.Property(e => e.Invoiceno).HasColumnName("invoiceno");
            entity.Property(e => e.LastPrintDate)
                .HasColumnType("datetime")
                .HasColumnName("lastPrintDate");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.Memocode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("memocode");
            entity.Property(e => e.Misc)
                .HasColumnType("money")
                .HasColumnName("misc");
            entity.Property(e => e.OrderNo).HasColumnName("orderNO");
            entity.Property(e => e.Paidamt)
                .HasColumnType("money")
                .HasColumnName("paidamt");
            entity.Property(e => e.PayDiscount)
                .HasColumnType("money")
                .HasColumnName("pay_discount");
            entity.Property(e => e.PayWriteoff)
                .HasColumnType("money")
                .HasColumnName("pay_writeoff");
            entity.Property(e => e.PaymentNo).HasColumnName("paymentNo");
            entity.Property(e => e.Paymentcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("paymentcode");
            entity.Property(e => e.PrintCount).HasColumnName("printCount");
            entity.Property(e => e.PublicFileUrl)
                .HasMaxLength(255)
                .HasColumnName("public_file_url");
            entity.Property(e => e.QbBatchDate)
                .HasColumnType("datetime")
                .HasColumnName("qb_batch_date");
            entity.Property(e => e.QbBatchNo).HasColumnName("qb_batch_no");
            entity.Property(e => e.QbCmBatchDate)
                .HasColumnType("datetime")
                .HasColumnName("qb_cm_batch_date");
            entity.Property(e => e.QbCmBatchNo).HasColumnName("qb_cm_batch_no");
            entity.Property(e => e.ReturnId)
                .HasMaxLength(18)
                .IsFixedLength()
                .HasColumnName("return_id");
            entity.Property(e => e.Rowguid).HasColumnName("rowguid");
            entity.Property(e => e.Salesrep1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep1");
            entity.Property(e => e.Salesrep2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep2");
            entity.Property(e => e.Salesrep3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep3");
            entity.Property(e => e.Salesrep4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep4");
            entity.Property(e => e.Salesrep5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep5");
            entity.Property(e => e.ShipTo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("shipTo");
            entity.Property(e => e.ShiptoStore)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("shiptoStore");
            entity.Property(e => e.Shipvia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("shipvia");
            entity.Property(e => e.SoldInvoiceno).HasColumnName("sold_invoiceno");
            entity.Property(e => e.Sosno).HasColumnName("sosno");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.Subtotal)
                .HasColumnType("money")
                .HasColumnName("subtotal");
            entity.Property(e => e.Tax)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("tax");
            entity.Property(e => e.Tax1)
                .HasColumnType("money")
                .HasColumnName("tax1");
            entity.Property(e => e.Tax2)
                .HasColumnType("money")
                .HasColumnName("tax2");
            entity.Property(e => e.Taxcode1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxcode1");
            entity.Property(e => e.Taxcode2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxcode2");
            entity.Property(e => e.Taxrate1)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("taxrate1");
            entity.Property(e => e.Taxrate2)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("taxrate2");
            entity.Property(e => e.Term)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("term");
            entity.Property(e => e.TmpCustomerpono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Tmp_customerpono");
            entity.Property(e => e.Total)
                .HasColumnType("money")
                .HasColumnName("total");
            entity.Property(e => e.TrackingNumber)
                .HasMaxLength(32)
                .HasColumnName("tracking_number");
            entity.Property(e => e.TrackingUrl)
                .HasMaxLength(255)
                .HasColumnName("tracking_url");
            entity.Property(e => e.TransactionId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("transaction_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.User1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user1");
            entity.Property(e => e.User2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user2");
            entity.Property(e => e.User3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user3");
            entity.Property(e => e.User4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user4");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.UserfDate)
                .HasColumnType("datetime")
                .HasColumnName("userf_date");
            entity.Property(e => e.Void)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("void");
            entity.Property(e => e.VoidDate)
                .HasColumnType("datetime")
                .HasColumnName("voidDate");
            entity.Property(e => e.VoidReason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("voidReason");
            entity.Property(e => e.Weight)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("weight");
        });

        modelBuilder.Entity<N41InvoiceDetailV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("N41_InvoiceDetail_V");

            entity.Property(e => e.Avgcost)
                .HasColumnType("money")
                .HasColumnName("avgcost");
            entity.Property(e => e.Bun1).HasColumnName("bun1");
            entity.Property(e => e.Bun10).HasColumnName("bun10");
            entity.Property(e => e.Bun11).HasColumnName("bun11");
            entity.Property(e => e.Bun12).HasColumnName("bun12");
            entity.Property(e => e.Bun13).HasColumnName("bun13");
            entity.Property(e => e.Bun14).HasColumnName("bun14");
            entity.Property(e => e.Bun15).HasColumnName("bun15");
            entity.Property(e => e.Bun2).HasColumnName("bun2");
            entity.Property(e => e.Bun3).HasColumnName("bun3");
            entity.Property(e => e.Bun4).HasColumnName("bun4");
            entity.Property(e => e.Bun5).HasColumnName("bun5");
            entity.Property(e => e.Bun6).HasColumnName("bun6");
            entity.Property(e => e.Bun7).HasColumnName("bun7");
            entity.Property(e => e.Bun8).HasColumnName("bun8");
            entity.Property(e => e.Bun9).HasColumnName("bun9");
            entity.Property(e => e.Bundle)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("bundle");
            entity.Property(e => e.BundlePerBox).HasColumnName("bundlePerBox");
            entity.Property(e => e.Cmno).HasColumnName("cmno");
            entity.Property(e => e.Cmreason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cmreason");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Comrate1)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate1");
            entity.Property(e => e.Comrate2)
                .HasColumnType("numeric(18, 4)")
                .HasColumnName("comrate2");
            entity.Property(e => e.Damagereason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("damagereason");
            entity.Property(e => e.DeletedInvoiceNo).HasColumnName("deletedInvoiceNo");
            entity.Property(e => e.ExtPrice)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("extPrice");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Intlcurrency)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Intlextprice).HasColumnType("numeric(38, 6)");
            entity.Property(e => e.Intlprice).HasColumnType("money");
            entity.Property(e => e.InvoiceNo).HasColumnName("invoiceNO");
            entity.Property(e => e.Line).HasColumnName("line");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.NumOfBundle).HasColumnName("numOfBundle");
            entity.Property(e => e.Numbox).HasColumnName("numbox");
            entity.Property(e => e.OriginalTotalUnit)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalTotalUnit");
            entity.Property(e => e.OriginalUnit1)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit1");
            entity.Property(e => e.OriginalUnit10)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit10");
            entity.Property(e => e.OriginalUnit11)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit11");
            entity.Property(e => e.OriginalUnit12)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit12");
            entity.Property(e => e.OriginalUnit13)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit13");
            entity.Property(e => e.OriginalUnit14)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit14");
            entity.Property(e => e.OriginalUnit15)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit15");
            entity.Property(e => e.OriginalUnit2)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit2");
            entity.Property(e => e.OriginalUnit3)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit3");
            entity.Property(e => e.OriginalUnit4)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit4");
            entity.Property(e => e.OriginalUnit5)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit5");
            entity.Property(e => e.OriginalUnit6)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit6");
            entity.Property(e => e.OriginalUnit7)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit7");
            entity.Property(e => e.OriginalUnit8)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit8");
            entity.Property(e => e.OriginalUnit9)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("originalUnit9");
            entity.Property(e => e.PcsPerBox).HasColumnName("pcsPerBox");
            entity.Property(e => e.PcsPerBundle).HasColumnName("pcsPerBundle");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Radid).HasColumnName("radid");
            entity.Property(e => e.Rano).HasColumnName("rano");
            entity.Property(e => e.Salesrep1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep1");
            entity.Property(e => e.Salesrep2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep2");
            entity.Property(e => e.Sodid).HasColumnName("sodid");
            entity.Property(e => e.SoldInvoiceno).HasColumnName("sold_invoiceno");
            entity.Property(e => e.Sono).HasColumnName("sono");
            entity.Property(e => e.Sosno).HasColumnName("sosno");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
            entity.Property(e => e.TaxRate)
                .HasColumnType("numeric(6, 2)")
                .HasColumnName("taxRate");
            entity.Property(e => e.Taxable)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("taxable");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.Totalbun).HasColumnName("totalbun");
            entity.Property(e => e.Unit1)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit1");
            entity.Property(e => e.Unit10)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit10");
            entity.Property(e => e.Unit11)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit11");
            entity.Property(e => e.Unit12)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit12");
            entity.Property(e => e.Unit13)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit13");
            entity.Property(e => e.Unit14)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit14");
            entity.Property(e => e.Unit15)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit15");
            entity.Property(e => e.Unit16)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit16");
            entity.Property(e => e.Unit17)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit17");
            entity.Property(e => e.Unit18)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit18");
            entity.Property(e => e.Unit19)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit19");
            entity.Property(e => e.Unit2)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit2");
            entity.Property(e => e.Unit20)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit20");
            entity.Property(e => e.Unit21)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit21");
            entity.Property(e => e.Unit22)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit22");
            entity.Property(e => e.Unit23)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit23");
            entity.Property(e => e.Unit24)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit24");
            entity.Property(e => e.Unit25)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit25");
            entity.Property(e => e.Unit26)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit26");
            entity.Property(e => e.Unit27)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit27");
            entity.Property(e => e.Unit28)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit28");
            entity.Property(e => e.Unit29)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit29");
            entity.Property(e => e.Unit3)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit3");
            entity.Property(e => e.Unit30)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit30");
            entity.Property(e => e.Unit4)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit4");
            entity.Property(e => e.Unit5)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit5");
            entity.Property(e => e.Unit6)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit6");
            entity.Property(e => e.Unit7)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit7");
            entity.Property(e => e.Unit8)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit8");
            entity.Property(e => e.Unit9)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit9");
            entity.Property(e => e.UserName)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.Warehouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("warehouse");
        });

        modelBuilder.Entity<N41StyleColorWoPdV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("N41_styleColor_wo_pd_v");

            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("category");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Descript)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descript");
            entity.Property(e => e.Division)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("division");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ohs)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("ohs");
            entity.Property(e => e.Season)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("season");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
        });

        modelBuilder.Entity<Picount>(entity =>
        {
            entity.HasKey(e => e.Pino).HasName("PK_PICount_1");

            entity.ToTable("PICount");

            entity.Property(e => e.Pino).HasColumnName("pino");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("createTime");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("createUser");
            entity.Property(e => e.Memo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("memo");
            entity.Property(e => e.Picomplete).HasColumnName("PIcomplete");
            entity.Property(e => e.PicompleteNo).HasColumnName("PIcompleteNo");
            entity.Property(e => e.Pidate)
                .HasColumnType("datetime")
                .HasColumnName("pidate");
            entity.Property(e => e.Pireason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("pireason");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ref");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.TagNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tagNumber");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("updateTime");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("updateUser");
            entity.Property(e => e.Warehouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("warehouse");
        });

        modelBuilder.Entity<PicountItem>(entity =>
        {
            entity.HasKey(e => e.InventoryId);

            entity.ToTable("PICountItem");

            entity.Property(e => e.InventoryId).HasColumnName("inventoryId");
            entity.Property(e => e.Binlocation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("binlocation");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Location)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("location");
            entity.Property(e => e.Logdate)
                .HasColumnType("datetime")
                .HasColumnName("logdate");
            entity.Property(e => e.Logno).HasColumnName("logno");
            entity.Property(e => e.Lotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("lotno");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.Picomplete).HasColumnName("PIcomplete");
            entity.Property(e => e.Pino).HasColumnName("pino");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ref");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");
            entity.Property(e => e.Transferno).HasColumnName("transferno");
            entity.Property(e => e.Unit1)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit1");
            entity.Property(e => e.Unit10)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit10");
            entity.Property(e => e.Unit11)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit11");
            entity.Property(e => e.Unit12)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit12");
            entity.Property(e => e.Unit13)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit13");
            entity.Property(e => e.Unit14)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit14");
            entity.Property(e => e.Unit15)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit15");
            entity.Property(e => e.Unit16)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit16");
            entity.Property(e => e.Unit17)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit17");
            entity.Property(e => e.Unit18)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit18");
            entity.Property(e => e.Unit19)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit19");
            entity.Property(e => e.Unit2)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit2");
            entity.Property(e => e.Unit20)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit20");
            entity.Property(e => e.Unit21)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit21");
            entity.Property(e => e.Unit22)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit22");
            entity.Property(e => e.Unit23)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit23");
            entity.Property(e => e.Unit24)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit24");
            entity.Property(e => e.Unit25)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit25");
            entity.Property(e => e.Unit26)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit26");
            entity.Property(e => e.Unit27)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit27");
            entity.Property(e => e.Unit28)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit28");
            entity.Property(e => e.Unit29)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit29");
            entity.Property(e => e.Unit3)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit3");
            entity.Property(e => e.Unit30)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit30");
            entity.Property(e => e.Unit4)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit4");
            entity.Property(e => e.Unit5)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit5");
            entity.Property(e => e.Unit6)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit6");
            entity.Property(e => e.Unit7)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit7");
            entity.Property(e => e.Unit8)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit8");
            entity.Property(e => e.Unit9)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit9");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("updateDate");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("updateUser");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.Vendor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("vendor");
            entity.Property(e => e.WareHouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("wareHouse");

            entity.HasOne(d => d.PinoNavigation).WithMany(p => p.PicountItems)
                .HasForeignKey(d => d.Pino)
                .HasConstraintName("FK_PICountItem_PICount");
        });

        modelBuilder.Entity<PicountItemDetail>(entity =>
        {
            entity.ToTable("PICountItemDetail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InventoryId).HasColumnName("inventoryId");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.Size)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size");
            entity.Property(e => e.Unit)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("unit");
            entity.Property(e => e.Upcno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("upcno");

            entity.HasOne(d => d.Inventory).WithMany(p => p.PicountItemDetails)
                .HasForeignKey(d => d.InventoryId)
                .HasConstraintName("FK_PICountItemDetail_PICountItem");
        });

        modelBuilder.Entity<PicountItemMobileV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PICountItemMobile_v");

            entity.Property(e => e.Binlocation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("binlocation");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Descript)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descript");
            entity.Property(e => e.InventoryId).HasColumnName("inventoryId");
            entity.Property(e => e.Location)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("location");
            entity.Property(e => e.Logdate)
                .HasColumnType("datetime")
                .HasColumnName("logdate");
            entity.Property(e => e.Lotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("lotno");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.Picomplete).HasColumnName("PIcomplete");
            entity.Property(e => e.Pino).HasColumnName("pino");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ref");
            entity.Property(e => e.Size)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");
            entity.Property(e => e.Transferno).HasColumnName("transferno");
            entity.Property(e => e.Unit)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit");
            entity.Property(e => e.Unit1)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit1");
            entity.Property(e => e.Unit10)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit10");
            entity.Property(e => e.Unit11)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit11");
            entity.Property(e => e.Unit12)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit12");
            entity.Property(e => e.Unit13)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit13");
            entity.Property(e => e.Unit14)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit14");
            entity.Property(e => e.Unit15)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit15");
            entity.Property(e => e.Unit2)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit2");
            entity.Property(e => e.Unit3)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit3");
            entity.Property(e => e.Unit4)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit4");
            entity.Property(e => e.Unit5)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit5");
            entity.Property(e => e.Unit6)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit6");
            entity.Property(e => e.Unit7)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit7");
            entity.Property(e => e.Unit8)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit8");
            entity.Property(e => e.Unit9)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit9");
            entity.Property(e => e.Upcno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("upcno");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("updateDate");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("updateUser");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.Vendor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("vendor");
            entity.Property(e => e.WareHouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("wareHouse");
        });

        modelBuilder.Entity<PicountItemV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PICountItem_v");

            entity.Property(e => e.Binlocation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("binlocation");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("color");
            entity.Property(e => e.Descript)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descript");
            entity.Property(e => e.InventoryId).HasColumnName("inventoryId");
            entity.Property(e => e.Location)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("location");
            entity.Property(e => e.Logdate)
                .HasColumnType("datetime")
                .HasColumnName("logdate");
            entity.Property(e => e.Logno).HasColumnName("logno");
            entity.Property(e => e.Lotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("lotno");
            entity.Property(e => e.Memo)
                .HasMaxLength(4000)
                .HasColumnName("memo");
            entity.Property(e => e.Picomplete).HasColumnName("PIcomplete");
            entity.Property(e => e.Pino).HasColumnName("pino");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ref");
            entity.Property(e => e.Size1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size1");
            entity.Property(e => e.Size10)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size10");
            entity.Property(e => e.Size11)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size11");
            entity.Property(e => e.Size12)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size12");
            entity.Property(e => e.Size13)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size13");
            entity.Property(e => e.Size14)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size14");
            entity.Property(e => e.Size15)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size15");
            entity.Property(e => e.Size2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size2");
            entity.Property(e => e.Size3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size3");
            entity.Property(e => e.Size4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size4");
            entity.Property(e => e.Size5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size5");
            entity.Property(e => e.Size6)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size6");
            entity.Property(e => e.Size7)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size7");
            entity.Property(e => e.Size8)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size8");
            entity.Property(e => e.Size9)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("size9");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.Style)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("style");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");
            entity.Property(e => e.Transferno).HasColumnName("transferno");
            entity.Property(e => e.Unit1)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit1");
            entity.Property(e => e.Unit10)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit10");
            entity.Property(e => e.Unit11)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit11");
            entity.Property(e => e.Unit12)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit12");
            entity.Property(e => e.Unit13)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit13");
            entity.Property(e => e.Unit14)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit14");
            entity.Property(e => e.Unit15)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit15");
            entity.Property(e => e.Unit16)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit16");
            entity.Property(e => e.Unit17)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit17");
            entity.Property(e => e.Unit18)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit18");
            entity.Property(e => e.Unit19)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit19");
            entity.Property(e => e.Unit2)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit2");
            entity.Property(e => e.Unit20)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit20");
            entity.Property(e => e.Unit21)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit21");
            entity.Property(e => e.Unit22)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit22");
            entity.Property(e => e.Unit23)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit23");
            entity.Property(e => e.Unit24)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit24");
            entity.Property(e => e.Unit25)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit25");
            entity.Property(e => e.Unit26)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit26");
            entity.Property(e => e.Unit27)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit27");
            entity.Property(e => e.Unit28)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit28");
            entity.Property(e => e.Unit29)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit29");
            entity.Property(e => e.Unit3)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit3");
            entity.Property(e => e.Unit30)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit30");
            entity.Property(e => e.Unit4)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit4");
            entity.Property(e => e.Unit5)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit5");
            entity.Property(e => e.Unit6)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit6");
            entity.Property(e => e.Unit7)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit7");
            entity.Property(e => e.Unit8)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit8");
            entity.Property(e => e.Unit9)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("unit9");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("updateDate");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("updateUser");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("userName");
            entity.Property(e => e.UserTime)
                .HasColumnType("datetime")
                .HasColumnName("userTime");
            entity.Property(e => e.Vendor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("vendor");
            entity.Property(e => e.WareHouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("wareHouse");
        });

        modelBuilder.Entity<PicountV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PICount_v");

            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("createTime");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("createUser");
            entity.Property(e => e.LastStyle)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("lastStyle");
            entity.Property(e => e.Memo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("memo");
            entity.Property(e => e.Picomplete).HasColumnName("PIcomplete");
            entity.Property(e => e.PicompleteNo).HasColumnName("PIcompleteNo");
            entity.Property(e => e.Pidate)
                .HasColumnType("datetime")
                .HasColumnName("pidate");
            entity.Property(e => e.Pino).HasColumnName("pino");
            entity.Property(e => e.Pireason)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("pireason");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ref");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("status");
            entity.Property(e => e.TagNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tagNumber");
            entity.Property(e => e.TotalUnit)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("totalUnit");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("updateTime");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("updateUser");
            entity.Property(e => e.Warehouse)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("warehouse");
        });

        modelBuilder.Entity<ProductDetail>(entity =>
        {
            entity.ToTable("ProductDetail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AgeGroup)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ageGroup");
            entity.Property(e => e.BeltType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("beltType");
            entity.Property(e => e.BodyType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("bodyType");
            entity.Property(e => e.Care)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("care");
            entity.Property(e => e.CategoryCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("categoryCode");
            entity.Property(e => e.ChestSize)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("chestSize");
            entity.Property(e => e.ClosureType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("closureType");
            entity.Property(e => e.CollarType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("collarType");
            entity.Property(e => e.Color)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.ColorCode)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("colorCode");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("createTime");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("createUser");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Description1)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description1");
            entity.Property(e => e.Dimensions)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("dimensions");
            entity.Property(e => e.Feature1)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature1");
            entity.Property(e => e.Feature2)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature2");
            entity.Property(e => e.Feature3)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature3");
            entity.Property(e => e.Feature4)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature4");
            entity.Property(e => e.Feature5)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature5");
            entity.Property(e => e.FitType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("fitType");
            entity.Property(e => e.Keywords)
                .HasMaxLength(1023)
                .IsUnicode(false)
                .HasColumnName("keywords");
            entity.Property(e => e.LegStyle)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("legStyle");
            entity.Property(e => e.Legal)
                .HasMaxLength(1023)
                .IsUnicode(false)
                .HasColumnName("legal");
            entity.Property(e => e.LengthType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("lengthType");
            entity.Property(e => e.LongDescription)
                .HasMaxLength(2047)
                .IsUnicode(false)
                .HasColumnName("longDescription");
            entity.Property(e => e.LongDescription1)
                .HasMaxLength(2047)
                .IsUnicode(false)
                .HasColumnName("longDescription1");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("materialCode");
            entity.Property(e => e.Msrp)
                .HasColumnType("money")
                .HasColumnName("msrp");
            entity.Property(e => e.Neckline)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("neckline");
            entity.Property(e => e.Occasion)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("occasion");
            entity.Property(e => e.Origin)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("origin");
            entity.Property(e => e.Pattern)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("pattern");
            entity.Property(e => e.Pocket)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("pocket");
            entity.Property(e => e.ProductStyle)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("productStyle");
            entity.Property(e => e.Prop65)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("prop65");
            entity.Property(e => e.SizeCode)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("sizeCode");
            entity.Property(e => e.Sku)
                .HasMaxLength(63)
                .IsUnicode(false)
                .HasColumnName("sku");
            entity.Property(e => e.SleeveLength)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("sleeveLength");
            entity.Property(e => e.SpecialSize)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("specialSize");
            entity.Property(e => e.Style)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("style");
            entity.Property(e => e.StyleId).HasColumnName("styleId");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("taxCode");
            entity.Property(e => e.Theme)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("theme");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("title");
            entity.Property(e => e.Upc)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("upc");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("updateTime");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("updateUser");
            entity.Property(e => e.WaistFit)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("waistFit");
            entity.Property(e => e.WaistSize)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("waistSize");
            entity.Property(e => e.Warranty)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("warranty");
            entity.Property(e => e.WashType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("washType");
            entity.Property(e => e.Weight).HasColumnName("weight");
        });

        modelBuilder.Entity<ProductDetailPhoto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ProductDetailPhoto");

            entity.Property(e => e.Color)
                .HasMaxLength(31)
                .HasColumnName("color");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.ProductId).HasColumnName("productId");
            entity.Property(e => e.Style)
                .HasMaxLength(31)
                .HasColumnName("style");
            entity.Property(e => e.Tag)
                .HasMaxLength(1023)
                .HasColumnName("tag");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("updateTime");
            entity.Property(e => e.UserId)
                .HasMaxLength(31)
                .HasColumnName("userId");
        });

        modelBuilder.Entity<ProductDetailV>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ProductDetail_V");

            entity.Property(e => e.AgeGroup)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ageGroup");
            entity.Property(e => e.BeltType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("beltType");
            entity.Property(e => e.BodyType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("bodyType");
            entity.Property(e => e.Care)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("care");
            entity.Property(e => e.CategoryCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("categoryCode");
            entity.Property(e => e.ChestSize)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("chestSize");
            entity.Property(e => e.ClosureType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("closureType");
            entity.Property(e => e.CollarType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("collarType");
            entity.Property(e => e.Color)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.ColorCode)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("colorCode");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("createTime");
            entity.Property(e => e.CreateUser)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("createUser");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Dimensions)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("dimensions");
            entity.Property(e => e.Feature1)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature1");
            entity.Property(e => e.Feature2)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature2");
            entity.Property(e => e.Feature3)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature3");
            entity.Property(e => e.Feature4)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature4");
            entity.Property(e => e.Feature5)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("feature5");
            entity.Property(e => e.FitType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("fitType");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Keywords)
                .HasMaxLength(1023)
                .IsUnicode(false)
                .HasColumnName("keywords");
            entity.Property(e => e.LegStyle)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("legStyle");
            entity.Property(e => e.Legal)
                .HasMaxLength(1023)
                .IsUnicode(false)
                .HasColumnName("legal");
            entity.Property(e => e.LengthType)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("lengthType");
            entity.Property(e => e.LongDescription)
                .HasMaxLength(2047)
                .IsUnicode(false)
                .HasColumnName("longDescription");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("materialCode");
            entity.Property(e => e.Msrp)
                .HasColumnType("money")
                .HasColumnName("msrp");
            entity.Property(e => e.Neckline)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("neckline");
            entity.Property(e => e.Occasion)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("occasion");
            entity.Property(e => e.Origin)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("origin");
            entity.Property(e => e.Pattern)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("pattern");
            entity.Property(e => e.Pocket)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("pocket");
            entity.Property(e => e.ProductStyle)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("productStyle");
            entity.Property(e => e.Prop65)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("prop65");
            entity.Property(e => e.SizeCode)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("sizeCode");
            entity.Property(e => e.Sku)
                .HasMaxLength(63)
                .IsUnicode(false)
                .HasColumnName("sku");
            entity.Property(e => e.SleeveLength)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("sleeveLength");
            entity.Property(e => e.SpecialSize)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("specialSize");
            entity.Property(e => e.Style)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("style");
            entity.Property(e => e.StyleId).HasColumnName("styleId");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("taxCode");
            entity.Property(e => e.Theme)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("theme");
            entity.Property(e => e.Upc)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("upc");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("updateTime");
            entity.Property(e => e.UpdateUser)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("updateUser");
            entity.Property(e => e.WaistFit)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("waistFit");
            entity.Property(e => e.WaistSize)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("waistSize");
            entity.Property(e => e.Warranty)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("warranty");
            entity.Property(e => e.WashType)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("washType");
            entity.Property(e => e.Weight).HasColumnName("weight");
        });

        modelBuilder.Entity<ReverseDelivery>(entity =>
        {
            entity.HasKey(e => e.Rid);

            entity.ToTable("Reverse_Deliveries");

            entity.Property(e => e.Rid).HasColumnName("rid");
            entity.Property(e => e.CarrierName)
                .HasMaxLength(8)
                .HasColumnName("carrier_name");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Gid)
                .HasMaxLength(64)
                .HasColumnName("gid");
            entity.Property(e => e.Id)
                .HasMaxLength(18)
                .HasColumnName("id");
            entity.Property(e => e.OrderId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("order_id");
            entity.Property(e => e.PublicFileUrl)
                .HasMaxLength(255)
                .HasColumnName("public_file_url");
            entity.Property(e => e.ReturnId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("return_id");
            entity.Property(e => e.TrackingNumber)
                .HasMaxLength(64)
                .HasColumnName("tracking_number");
            entity.Property(e => e.TrackingUrl)
                .HasMaxLength(255)
                .HasColumnName("tracking_url");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<ShopifyReturn>(entity =>
        {
            entity.ToTable("Shopify_Returns");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerNote)
                .HasMaxLength(500)
                .HasColumnName("customer_note");
            entity.Property(e => e.DeclineNote)
                .HasMaxLength(500)
                .HasColumnName("decline_note");
            entity.Property(e => e.DeclineReason)
                .HasMaxLength(20)
                .HasColumnName("decline_reason");
            entity.Property(e => e.Gid)
                .HasMaxLength(64)
                .HasColumnName("gid");
            entity.Property(e => e.LineItemBarcode)
                .HasMaxLength(16)
                .HasColumnName("line_item_barcode");
            entity.Property(e => e.LineItemDiscount)
                .HasColumnType("money")
                .HasColumnName("line_item_discount");
            entity.Property(e => e.LineItemPrice)
                .HasColumnType("money")
                .HasColumnName("line_item_price");
            entity.Property(e => e.LineItemSku)
                .HasMaxLength(64)
                .HasColumnName("line_item_sku");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.OrderId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("order_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RestockingFee)
                .HasColumnType("money")
                .HasColumnName("restocking_fee");
            entity.Property(e => e.ReturnId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("return_id");
            entity.Property(e => e.ReturnLineItemId)
                .HasMaxLength(64)
                .HasColumnName("return_line_item_id");
            entity.Property(e => e.ReturnReason)
                .HasMaxLength(20)
                .HasColumnName("return_reason");
            entity.Property(e => e.ReturnReasonNote)
                .HasMaxLength(255)
                .HasColumnName("return_reason_note");
            entity.Property(e => e.ReturnShippingFee)
                .HasColumnType("money")
                .HasColumnName("return_shipping_fee");
            entity.Property(e => e.Status)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<ShopifyShipCode>(entity =>
        {
            entity.ToTable("Shopify_ShipCodes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(63)
                .HasColumnName("code");
            entity.Property(e => e.OrderType)
                .HasMaxLength(15)
                .HasColumnName("orderType");
            entity.Property(e => e.ShipperCode)
                .HasMaxLength(31)
                .HasColumnName("shipperCode");
        });

        modelBuilder.Entity<ShopifySoN41So>(entity =>
        {
            entity.ToTable("Shopify_SO_N41_SO", tb => tb.HasTrigger("tr_shopify_n41_so_insert"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CancelReason)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("cancel_reason");
            entity.Property(e => e.FinancialStatus)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("financial_status");
            entity.Property(e => e.FulfillmentStatus)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("fulfillment_status");
            entity.Property(e => e.MarketPlaceName)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("market_place_name");
            entity.Property(e => e.N41SoNo).HasColumnName("n41_so_no");
            entity.Property(e => e.N41SoType)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("n41_so_type");
            entity.Property(e => e.ShopifyAppId)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("shopify_app_id");
            entity.Property(e => e.ShopifyId).HasColumnName("shopify_id");
            entity.Property(e => e.TrackingNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tracking_no");
        });

        modelBuilder.Entity<SquareCustomer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SquareCustomer_1");

            entity.ToTable("SquareCustomer");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .IsFixedLength()
                .HasColumnName("id");
            entity.Property(e => e.Birthday)
                .HasMaxLength(16)
                .IsFixedLength()
                .HasColumnName("birthday");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(500)
                .IsFixedLength()
                .HasColumnName("company_name");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreationSource)
                .HasMaxLength(16)
                .IsFixedLength()
                .HasColumnName("creation_source");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(254)
                .IsFixedLength()
                .HasColumnName("email_address");
            entity.Property(e => e.FamilyName)
                .HasMaxLength(300)
                .IsFixedLength()
                .HasColumnName("family_name");
            entity.Property(e => e.GivenName)
                .HasMaxLength(300)
                .IsFixedLength()
                .HasColumnName("given_name");
            entity.Property(e => e.Nickname)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("nickname");
            entity.Property(e => e.Note)
                .HasMaxLength(1000)
                .IsFixedLength()
                .HasColumnName("note");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("phone_number");
            entity.Property(e => e.ReferenceId)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("reference_id");
            entity.Property(e => e.TaxIds)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("tax_ids");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<StyleD>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("StyleD");

            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Style)
                .HasMaxLength(255)
                .HasColumnName("style");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Temp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("temp");

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasColumnName("date");
            entity.Property(e => e.Po)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PO");
            entity.Property(e => e.TransactionId)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("transaction_id");
        });

        modelBuilder.Entity<TokenInfo>(entity =>
        {
            entity.Property(e => e.UserName).HasMaxLength(30);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("active");
            entity.Property(e => e.ConfirmScanPack)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("confirmScanPack");
            entity.Property(e => e.DefEmailAccntname)
                .HasMaxLength(50)
                .HasColumnName("def_email_accntname");
            entity.Property(e => e.DefWh)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("def_wh");
            entity.Property(e => e.Descript)
                .HasMaxLength(800)
                .HasColumnName("descript");
            entity.Property(e => e.Division)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("division");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
            entity.Property(e => e.Ipoduser)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ipoduser");
            entity.Property(e => e.IsLock)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("is_lock");
            entity.Property(e => e.LatestTryLoginDate)
                .HasColumnType("datetime")
                .HasColumnName("latest_try_login_date");
            entity.Property(e => e.LockCount).HasColumnName("lock_count");
            entity.Property(e => e.LoginFailCount).HasColumnName("login_fail_count");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("name");
            entity.Property(e => e.NvltUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("nvltUser");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("password");
            entity.Property(e => e.PricelevelFrom)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("pricelevel_from");
            entity.Property(e => e.PricelevelTo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("pricelevel_to");
            entity.Property(e => e.PrinterCcreceipt)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Printer_CCReceipt");
            entity.Property(e => e.PrinterShippingLabel)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Printer_ShippingLabel");
            entity.Property(e => e.Salesrep)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("salesrep");
            entity.Property(e => e.Scanpackpassword)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SecurityKey)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("security_key");
            entity.Property(e => e.SecurityLevel)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("security_level");
            entity.Property(e => e.SrGroup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sr_group");
            entity.Property(e => e.SrManager)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sr_manager");
            entity.Property(e => e.Theme)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("theme");
            entity.Property(e => e.UploadDirectory)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("upload_directory");
            entity.Property(e => e.UserGroup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("user_group");
            entity.Property(e => e.UserType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("user_type");
            entity.Property(e => e.ViewCost)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("view_cost");
        });

        modelBuilder.Entity<UserOption>(entity =>
        {
            entity.ToTable("UserOption");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category).HasMaxLength(64);
            entity.Property(e => e.DataValue).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(64);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.Property(e => e.RoleId).HasMaxLength(128);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
