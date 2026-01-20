using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PrintPDF.Models;

public partial class N41Entities : DbContext
{
    public N41Entities()        
    {        
    }    

    public N41Entities(DbContextOptions<N41Entities> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceD> InvoiceDs { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<PickH> PickHs { get; set; }

    public virtual DbSet<PickD> PickDs { get; set; }

    public virtual DbSet<PickPrepack> PickPrepacks { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentCode> PaymentCodes { get; set; }

    public virtual DbSet<PaymentD> PaymentDs { get; set; }

    public virtual DbSet<PaymentDCredit> PaymentDCredits { get; set; }

    public virtual DbSet<PaymentDCreditBack> PaymentDCreditBacks { get; set; }

    public virtual DbSet<SerialNo> SerialNos { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<SOH> SOHs { get; set; }

    public virtual DbSet<SOD> SODs { get; set; }

    public virtual DbSet<SosH> SosHs { get; set; }

    public virtual DbSet<SosD> SosDs { get; set; }

    public virtual DbSet<ScanPackH> ScanPackHs { get; set; }

    public virtual DbSet<ScanPackBoxH> ScanPackBoxHs { get; set; }

    public virtual DbSet<ScanPackBoxD> ScanPackBoxDs { get; set; }

    public virtual DbSet<Store> Stores { get; set; }

    public virtual DbSet<StyleColor> StyleColors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.EnableSensitiveDataLogging();
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("NVLT_INV", tb =>
            {
                tb.HasTrigger("MSmerge_del_CC30774543E14E9F92E87B5140D3EA30");
                tb.HasTrigger("MSmerge_ins_CC30774543E14E9F92E87B5140D3EA30");
                tb.HasTrigger("MSmerge_upd_CC30774543E14E9F92E87B5140D3EA30");
                tb.HasTrigger("tr_nvlt_inv_delete");
                tb.HasTrigger("tr_nvlt_inv_insert");
                tb.HasTrigger("tr_nvlt_inv_update");
            });

            entity.HasIndex(e => new { e.InvoiceDate, e.Invoiceno }, "IX_NVLT_INV")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.FactorBatchno, e.Invoiceno }, "IX_NVLT_INV_1").HasFillFactor(80);

            entity.HasIndex(e => e.Cmno, "IX_NVLT_INV_CMNO").HasFillFactor(80);

            entity.HasIndex(e => e.Cmno, "IX_NVLT_INV_CMNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Cmno, e.InvoiceDate }, "IX_NVLT_INV_CMNO_INVDATE").HasFillFactor(80);

            entity.HasIndex(e => new { e.Customer, e.Customerpono }, "IX_NVLT_INV_CUSTOMER").HasFillFactor(80);

            entity.HasIndex(e => new { e.InvoiceDate, e.Invoiceno }, "IX_NVLT_INV_INVOICEDATEINVOICENO").HasFillFactor(80);

            entity.HasIndex(e => e.Invoiceno, "IX_NVLT_INV_Invoiceno").HasFillFactor(80);

            entity.HasIndex(e => e.Invoiceno, "IX_NVLT_INV_Invoiceno_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Cmno, e.Status, e.Invoiceno, e.Division }, "_dta_index_NVLT_INV_9_850102069__K2_K4_K1_K20").HasFillFactor(80);

            entity.Property(e => e.BillTo).IsFixedLength();
            entity.Property(e => e.Bol).IsFixedLength();
            entity.Property(e => e.CitAppCode).IsFixedLength();
            entity.Property(e => e.CitRef).IsFixedLength();
            entity.Property(e => e.CitSent).IsFixedLength();
            entity.Property(e => e.Comm1paid).IsFixedLength();
            entity.Property(e => e.Comm2paid).IsFixedLength();
            entity.Property(e => e.CommPaid).IsFixedLength();
            entity.Property(e => e.CreateUser).IsFixedLength();
            entity.Property(e => e.Customer).IsFixedLength();
            entity.Property(e => e.Customerpono).IsFixedLength();
            entity.Property(e => e.Dc).IsFixedLength();
            entity.Property(e => e.Division).IsFixedLength();
            entity.Property(e => e.Factor).IsFixedLength();
            entity.Property(e => e.FactorFileCreateYn).IsFixedLength();
            entity.Property(e => e.Memocode).IsFixedLength();
            entity.Property(e => e.Paymentcode).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Salesrep1).IsFixedLength();
            entity.Property(e => e.Salesrep2).IsFixedLength();
            entity.Property(e => e.Salesrep3).IsFixedLength();
            entity.Property(e => e.Salesrep4).IsFixedLength();
            entity.Property(e => e.Salesrep5).IsFixedLength();
            entity.Property(e => e.ShiptoStore).IsFixedLength();
            entity.Property(e => e.Shipvia).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.Taxcode1).IsFixedLength();
            entity.Property(e => e.Taxcode2).IsFixedLength();
            entity.Property(e => e.Term).IsFixedLength();
            entity.Property(e => e.TmpCustomerpono).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.Void).IsFixedLength();
            entity.Property(e => e.VoidReason).IsFixedLength();
        });

        modelBuilder.Entity<InvoiceD>(entity =>
        {
            entity.ToTable("NVLT_INVD", tb =>
            {
                tb.HasTrigger("MSmerge_del_AF296628393344E0A64B394CB18C9AD1");
                tb.HasTrigger("MSmerge_ins_AF296628393344E0A64B394CB18C9AD1");
                tb.HasTrigger("MSmerge_upd_AF296628393344E0A64B394CB18C9AD1");
                tb.HasTrigger("TR_NVLT_invd_DELETE");
                tb.HasTrigger("tr_nvlt_invd_insert");
                tb.HasTrigger("tr_nvlt_invd_update");
            });

            entity.HasIndex(e => e.Cmno, "IX_NVLT_INVD_CMNO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Cmno, e.Sosno }, "IX_NVLT_INVD_CMNO_SOSNO").HasFillFactor(80);

            entity.HasIndex(e => e.InvoiceNo, "IX_NVLT_INVD_INVNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "IX_NVLT_INVD_SODID").HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "IX_NVLT_INVD_SODID_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Sono, "IX_NVLT_INVD_SONO").HasFillFactor(80);

            entity.HasIndex(e => e.Sosno, "IX_NVLT_INVD_SOSNO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "IX_NVLT_INVD_STYLECOLOR").HasFillFactor(80);

            entity.HasIndex(e => e.Style, "IX_NVLT_INVD_Style").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Warehouse, e.InvoiceNo, e.Cmno }, "IX_NVLT_INVD_scwic").HasFillFactor(80);

            entity.HasIndex(e => new { e.Cmno, e.Style, e.Color, e.Line, e.Id, e.InvoiceNo, e.Rano }, "_dta_index_NVLT_INVD_9_1802541555__K2_K4_K5_K3_K6_K1_K68_39").HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "_dta_index_NVLT_INVD_9_1802541555__K67_39").HasFillFactor(80);

            entity.HasIndex(e => new { e.Rano, e.Cmno }, "_dta_index_NVLT_INVD_9_1802541555__K68_K2_1_3_4_5_6_39").HasFillFactor(80);

            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Bundle).IsFixedLength();
            entity.Property(e => e.Cmreason).IsFixedLength();
            entity.Property(e => e.Damagereason).IsFixedLength();
            entity.Property(e => e.Intlcurrency).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Salesrep1).IsFixedLength();
            entity.Property(e => e.Salesrep2).IsFixedLength();
            entity.Property(e => e.Taxable).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("NVLT_inventory", tb =>
            {
                tb.HasTrigger("MSmerge_del_14896EFBB2E64E348C6D1BA47AD79936");
                tb.HasTrigger("MSmerge_ins_14896EFBB2E64E348C6D1BA47AD79936");
                tb.HasTrigger("MSmerge_upd_14896EFBB2E64E348C6D1BA47AD79936");
                tb.HasTrigger("tr_nvlt_inventory_delete");
                tb.HasTrigger("tr_nvlt_inventory_insert");
                tb.HasTrigger("tr_nvlt_inventory_update");
            });

            entity.HasIndex(e => new { e.PodId, e.Location }, "IX_NVLT_INVENTORY_PODIDLOCATION").HasFillFactor(80);

            entity.HasIndex(e => new { e.Pono, e.Style, e.Color }, "IX_NVLT_INVENTORY_PONOSTYLECOLOR").HasFillFactor(80);

            entity.HasIndex(e => e.PoReceiveNo, "IX_NVLT_INVENTORY_PO_RECEIVE_NO").HasFillFactor(80);

            entity.HasIndex(e => e.ProcessNo, "IX_NVLT_INVENTORY_PROCESSNO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "IX_NVLT_INVENTORY_STYLECOLOR").HasFillFactor(80);

            entity.HasIndex(e => new { e.PrLine, e.PrOrderno, e.Location, e.Style, e.Color, e.Logdate, e.InventoryId }, "IX_NVLT_inventory").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Logdate, e.WareHouse, e.InventoryId }, "IX_NVLT_inventory_1").HasFillFactor(80);

            entity.HasIndex(e => e.Lotno, "IX_NVLT_inventory_LOTNO").HasFillFactor(80);

            entity.HasIndex(e => e.Pino, "IX_NVLT_inventory_PINO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Ref, e.Location }, "IX_NVLT_inventory_ref_location").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.WareHouse, e.Location }, "IX_NVLT_inventory_sclw").HasFillFactor(80);

            entity.Property(e => e.ActualYn).IsFixedLength();
            entity.Property(e => e.Adjustment).IsFixedLength();
            entity.Property(e => e.AlterPack).IsFixedLength();
            entity.Property(e => e.BillExeclude).IsFixedLength();
            entity.Property(e => e.Bundle).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.DamageLocation).IsFixedLength();
            entity.Property(e => e.DamageReason).IsFixedLength();
            entity.Property(e => e.Detaildescr).IsFixedLength();
            entity.Property(e => e.Location).IsFixedLength();
            entity.Property(e => e.Lotno).IsFixedLength();
            entity.Property(e => e.Pocl).IsFixedLength();
            entity.Property(e => e.PoclColor).IsFixedLength();
            entity.Property(e => e.PoclStyle).IsFixedLength();
            entity.Property(e => e.PoclUsed).IsFixedLength();
            entity.Property(e => e.PrFinished).IsFixedLength();
            entity.Property(e => e.PrIssue).IsFixedLength();
            entity.Property(e => e.PrShipto).IsFixedLength();
            entity.Property(e => e.Previouscolor).IsFixedLength();
            entity.Property(e => e.ReceivingLoc).IsFixedLength();
            entity.Property(e => e.Ref).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Shipvia).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.Terms).IsFixedLength();
            entity.Property(e => e.UpdateUser).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.Vendor).IsFixedLength();
            entity.Property(e => e.WareHouse).IsFixedLength();
            entity.Property(e => e.WhTransfer).IsFixedLength();
            entity.Property(e => e.YardBase).IsFixedLength();
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentNo).HasName("PK_NVLT_PAYMENT");

            entity.ToTable("NVLT_payment", tb =>
            {
                tb.HasTrigger("MSmerge_del_1546A6E620444BABA5932F503EE3FBFC");
                tb.HasTrigger("MSmerge_ins_1546A6E620444BABA5932F503EE3FBFC");
                tb.HasTrigger("MSmerge_upd_1546A6E620444BABA5932F503EE3FBFC");
                tb.HasTrigger("tr_nvlt_payment_delete");
                tb.HasTrigger("tr_nvlt_payment_insert");
                tb.HasTrigger("tr_nvlt_payment_update");
            });

            entity.HasIndex(e => new { e.Account, e.PaymentNo }, "IX_NVLT_payment").HasFillFactor(80);

            entity.HasIndex(e => new { e.PaymentCode, e.PaymentNo }, "IX_NVLT_payment_1").HasFillFactor(80);

            entity.HasIndex(e => e.PaymentNo, "IX_NVLT_payment_NO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.PaymentNo, e.Customer, e.Division }, "_dta_index_NVLT_payment_9_1812969585__K12_K13_K31_2_3_4_5_6_7_8_9_10_11_16_19_20_28_29_30").HasFillFactor(80);

            entity.Property(e => e.PaymentNo).ValueGeneratedNever();
            entity.Property(e => e.Batchno).IsFixedLength();
            entity.Property(e => e.ChkDeposit).IsFixedLength();
            entity.Property(e => e.Createuser).IsFixedLength();
            entity.Property(e => e.CreditAuth).IsFixedLength();
            entity.Property(e => e.CreditAvs).IsFixedLength();
            entity.Property(e => e.CreditCvv2).IsFixedLength();
            entity.Property(e => e.CreditRef).IsFixedLength();
            entity.Property(e => e.CreditTroutD).IsFixedLength();
            entity.Property(e => e.Customer).IsFixedLength();
            entity.Property(e => e.Division).IsFixedLength();
            entity.Property(e => e.PaymentCode).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Transtype).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
        });

        modelBuilder.Entity<PaymentCode>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PK_NVLT_PAYMENTCODE");

            entity.ToTable("NVLT_paymentCode", tb =>
            {
                tb.HasTrigger("MSmerge_del_E305DDD4D5CF4E7ABB6ACD1635708E89");
                tb.HasTrigger("MSmerge_ins_E305DDD4D5CF4E7ABB6ACD1635708E89");
                tb.HasTrigger("MSmerge_upd_E305DDD4D5CF4E7ABB6ACD1635708E89");
                tb.HasTrigger("tr_nvlt_paymentcode_insert");
                tb.HasTrigger("tr_nvlt_paymentcode_update");
            });

            entity.Property(e => e.Code).IsFixedLength();
            entity.Property(e => e.Account).IsFixedLength();
            entity.Property(e => e.Cmmemocode).IsFixedLength();
            entity.Property(e => e.Codmo).IsFixedLength();
            entity.Property(e => e.Creditcard).IsFixedLength();
            entity.Property(e => e.Def).IsFixedLength();
            entity.Property(e => e.DefFg).IsFixedLength();
            entity.Property(e => e.DefLas).IsFixedLength();
            entity.Property(e => e.Factor).IsFixedLength();
            entity.Property(e => e.Invmemocode).IsFixedLength();
            entity.Property(e => e.Memocode).IsFixedLength();
            entity.Property(e => e.Pomemocode).IsFixedLength();
            entity.Property(e => e.Ramemocode).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
        });

        modelBuilder.Entity<PaymentD>(entity =>
        {
            entity.HasKey(e => new { e.PaymentNo, e.ChargeType, e.InvoiceNo, e.Cmno, e.AdjustId }).HasName("PK_NVLT_PAYMENTD");

            entity.ToTable("NVLT_paymentD", tb =>
            {
                tb.HasTrigger("MSmerge_del_1365521D4C544C05A03EC0219C82D034");
                tb.HasTrigger("MSmerge_ins_1365521D4C544C05A03EC0219C82D034");
                tb.HasTrigger("MSmerge_upd_1365521D4C544C05A03EC0219C82D034");
                tb.HasTrigger("tr_nvlt_paymentd_delete");
                tb.HasTrigger("tr_nvlt_paymentd_insert");
                tb.HasTrigger("tr_nvlt_paymentd_update");
            });

            entity.HasIndex(e => e.Cmno, "IX_NVLT_PAYMENTD_CMNO").HasFillFactor(80);

            entity.HasIndex(e => e.InvoiceNo, "IX_NVLT_PAYMENTD_INVOICENO").HasFillFactor(80);

            entity.HasIndex(e => new { e.PaymentNo, e.ChargeType, e.InvoiceNo, e.Cmno, e.AdjustId }, "IX_NVLT_paymentD_DESC")
                .IsDescending(true, false, false, false, false)
                .HasFillFactor(80);

            entity.Property(e => e.ChargeType).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
        });

        modelBuilder.Entity<PaymentDCredit>(entity =>
        {
            entity.HasKey(e => new { e.PaymentNo, e.ChargeType, e.InvoiceNo, e.Cmno, e.AdjustId, e.CreditType, e.CreditKeyno }).HasName("PK_NVLT_paymentD_Credit_1");

            entity.ToTable("NVLT_paymentD_Credit", tb =>
            {
                tb.HasTrigger("MSmerge_del_E1666B32D1F941378E9D359BA497A573");
                tb.HasTrigger("MSmerge_ins_E1666B32D1F941378E9D359BA497A573");
                tb.HasTrigger("MSmerge_upd_E1666B32D1F941378E9D359BA497A573");
                tb.HasTrigger("tr_nvlt_paymentd_credit_delete");
                tb.HasTrigger("tr_nvlt_paymentd_credit_insert");
                tb.HasTrigger("tr_nvlt_paymentd_credit_update");
            });

            entity.HasIndex(e => e.AdjustId, "IX_NVLT_paymentD_Credit_Adjid").HasFillFactor(80);

            entity.HasIndex(e => e.Cmno, "IX_NVLT_paymentD_Credit_Cmno").HasFillFactor(80);

            entity.HasIndex(e => new { e.PaymentNo, e.ChargeType, e.InvoiceNo, e.Cmno, e.AdjustId, e.CreditType, e.CreditKeyno }, "IX_NVLT_paymentD_Credit_DESC")
                .IsDescending(true, false, false, false, false, false, false)
                .HasFillFactor(80);

            entity.HasIndex(e => e.InvoiceNo, "IX_NVLT_paymentD_Credit_Invno").HasFillFactor(80);

            entity.HasIndex(e => e.CreditKeyno, "IX_NVLT_paymentD_Credit_Keyno").HasFillFactor(80);

            entity.Property(e => e.ChargeType).IsFixedLength();
            entity.Property(e => e.CreditType).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
        });

        modelBuilder.Entity<PaymentDCreditBack>(entity =>
        {
            entity.Property(e => e.ChargeType).IsFixedLength();
            entity.Property(e => e.CreditType).IsFixedLength();
        });

        modelBuilder.Entity<PickH>(entity =>
        {
            entity.HasKey(e => e.Pickno).HasName("PK_NVLT_PICKH");

            entity.ToTable("NVLT_pickH", tb =>
            {
                tb.HasTrigger("MSmerge_del_9DDC438C86B54D748B800E7DF6A9FC24");
                tb.HasTrigger("MSmerge_ins_9DDC438C86B54D748B800E7DF6A9FC24");
                tb.HasTrigger("MSmerge_upd_9DDC438C86B54D748B800E7DF6A9FC24");
                tb.HasTrigger("tr_nvlt_pickh_delete");
                tb.HasTrigger("tr_nvlt_pickh_insert");
                tb.HasTrigger("tr_nvlt_pickh_update");
            });

            entity.HasIndex(e => new { e.Pickno, e.Sono }, "IX_NVLT_pickH").HasFillFactor(80);

            entity.HasIndex(e => e.Sono, "IX_NVLT_pickH_1").HasFillFactor(80);

            entity.HasIndex(e => e.Sono, "IX_NVLT_pickH_2")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Pickno, "IX_NVLT_pickH_PICKNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.BatchNo, "IX_NVLT_pickH_batchNo").HasFillFactor(80);

            entity.Property(e => e.Pickno).ValueGeneratedNever();
            entity.Property(e => e.Bolno).IsFixedLength();
            entity.Property(e => e.CreateUser).IsFixedLength();
            entity.Property(e => e.Lastprintuser).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.UpdateUser).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
            entity.Property(e => e.WebPreAuthStatus).IsFixedLength();
        });

        modelBuilder.Entity<PickD>(entity =>
        {
            entity.HasKey(e => new { e.Pickno, e.Style, e.Color, e.Id }).HasName("PK_NVLT_PICKD");

            entity.ToTable("NVLT_pickD", tb =>
            {
                tb.HasTrigger("MSmerge_del_71BE3B1E253745E5BEF8C57C97C7C62C");
                tb.HasTrigger("MSmerge_ins_71BE3B1E253745E5BEF8C57C97C7C62C");
                tb.HasTrigger("MSmerge_upd_71BE3B1E253745E5BEF8C57C97C7C62C");
                tb.HasTrigger("tr_nvlt_pickd_delete");
                tb.HasTrigger("tr_nvlt_pickd_insert");
                tb.HasTrigger("tr_nvlt_pickd_update");
            });

            entity.HasIndex(e => e.Sodid, "IX_NVLT_PICKD_SODID").HasFillFactor(80);

            entity.HasIndex(e => e.Sono, "IX_NVLT_PICKD_SONO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Warehouse, e.Status }, "IX_NVLT_pickD").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "IX_NVLT_pickD_SC").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Status }, "IX_NVLT_pickD_SCS").HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "IX_NVLT_pickD_SODID_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Sono, "IX_NVLT_pickD_SONO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Pickno, "IX_NVLT_pickD_pickno").HasFillFactor(80);

            entity.HasIndex(e => e.Pickno, "IX_NVLT_pickD_pickno_desc")
                .IsDescending()
                .HasFillFactor(80);

            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Bundle).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<PickPrepack>(entity =>
        {
            entity.ToTable("NVLT_PICK_PREPACK", tb =>
            {
                tb.HasTrigger("MSmerge_del_CA1C9B983A3A4808B91CE4D25F9D3169");
                tb.HasTrigger("MSmerge_ins_CA1C9B983A3A4808B91CE4D25F9D3169");
                tb.HasTrigger("MSmerge_upd_CA1C9B983A3A4808B91CE4D25F9D3169");
            });

            entity.Property(e => e.Customer).IsFixedLength();
            entity.Property(e => e.Po).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
        });

        modelBuilder.Entity<SerialNo>(entity =>
        {
            entity.ToTable("NVLT_SERIALNO", tb => tb.HasTrigger("TR_delete_serial"));

            entity.Property(e => e.Serialkey).IsFixedLength();
        });

        modelBuilder.Entity<SOH>(entity =>
        {
            entity.ToTable("NVLT_SOH", tb =>
            {
                tb.HasTrigger("MSmerge_del_D42480BCEE6E424DA526CBC7F78E07D8");
                tb.HasTrigger("MSmerge_ins_D42480BCEE6E424DA526CBC7F78E07D8");
                tb.HasTrigger("MSmerge_upd_D42480BCEE6E424DA526CBC7F78E07D8");
                tb.HasTrigger("tr_nvlt_soh_delete");
                tb.HasTrigger("tr_nvlt_soh_insert");
                tb.HasTrigger("tr_nvlt_soh_update");
            });

            entity.HasIndex(e => new { e.CancelDate, e.Orderno }, "IX_NVLT_SOH").HasFillFactor(80);

            entity.HasIndex(e => new { e.Customer, e.CancelDate }, "IX_NVLT_SOH_1").HasFillFactor(80);

            entity.HasIndex(e => new { e.OrderDate, e.Orderno }, "IX_NVLT_SOH_2")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.CancelDate, "IX_NVLT_SOH_CANCELDATE").HasFillFactor(80);

            entity.HasIndex(e => e.Customer, "IX_NVLT_SOH_CUSTOMER").HasFillFactor(80);

            entity.HasIndex(e => new { e.Customer, e.Po }, "IX_NVLT_SOH_CUSTOMER_PO").HasFillFactor(80);

            entity.HasIndex(e => new { e.CancelDate, e.Orderno }, "IX_NVLT_SOH_CancelDate_Orderno").HasFillFactor(80);

            entity.HasIndex(e => e.Division, "IX_NVLT_SOH_DIVISION").HasFillFactor(80);

            entity.HasIndex(e => e.Orderno, "IX_NVLT_SOH_OND")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Orderno, "IX_NVLT_SOH_Orderno_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Po, e.Customer }, "IX_NVLT_SOH_PO").HasFillFactor(80);

            entity.HasIndex(e => new { e.OrderDate, e.Orderno }, "IX_NVLT_SOH__OrderDate_OrderNo").HasFillFactor(80);

            entity.Property(e => e.Orderno).ValueGeneratedNever();
            entity.Property(e => e.BillTo).IsFixedLength();
            entity.Property(e => e.Box).IsFixedLength();
            entity.Property(e => e.BulkOrder).IsFixedLength();
            entity.Property(e => e.CancelReason).IsFixedLength();
            entity.Property(e => e.CardExp).IsFixedLength();
            entity.Property(e => e.CcardCcv).IsFixedLength();
            entity.Property(e => e.CcardExpdt).IsFixedLength();
            entity.Property(e => e.CcardNum).IsFixedLength();
            entity.Property(e => e.CitAppCode).IsFixedLength();
            entity.Property(e => e.CitRefNo).IsFixedLength();
            entity.Property(e => e.Currency).IsFixedLength();
            entity.Property(e => e.Customer).IsFixedLength();
            entity.Property(e => e.Dc).IsFixedLength();
            entity.Property(e => e.Division).IsFixedLength();
            entity.Property(e => e.DoubleFreight).IsFixedLength();
            entity.Property(e => e.EmailProforma).IsFixedLength();
            entity.Property(e => e.ExcludeFreight).IsFixedLength();
            entity.Property(e => e.Factor).IsFixedLength();
            entity.Property(e => e.GroupPono).IsFixedLength();
            entity.Property(e => e.MemoCode).IsFixedLength();
            entity.Property(e => e.OrderDecision).IsFixedLength();
            entity.Property(e => e.Paymentcode).IsFixedLength();
            entity.Property(e => e.Po).IsFixedLength();
            entity.Property(e => e.Prepay).IsFixedLength();
            entity.Property(e => e.PriceLevel).IsFixedLength();
            entity.Property(e => e.ReleaseNo).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Salesrep1).IsFixedLength();
            entity.Property(e => e.Salesrep2).IsFixedLength();
            entity.Property(e => e.Salesrep3).IsFixedLength();
            entity.Property(e => e.Salesrep4).IsFixedLength();
            entity.Property(e => e.Salesrep5).IsFixedLength();
            entity.Property(e => e.ShipToStore).IsFixedLength();
            entity.Property(e => e.ShipVia).IsFixedLength();
            entity.Property(e => e.ShipWhole).IsFixedLength();
            entity.Property(e => e.SoCreditApprv).IsFixedLength();
            entity.Property(e => e.SoCreditDecline).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.SystemUpdated).IsFixedLength();
            entity.Property(e => e.Taxable1).IsFixedLength();
            entity.Property(e => e.Taxable2).IsFixedLength();
            entity.Property(e => e.Term).IsFixedLength();
            entity.Property(e => e.Tradeshow).IsFixedLength();
            entity.Property(e => e.Type).IsFixedLength();
            entity.Property(e => e.UpdateUser).IsFixedLength();
            entity.Property(e => e.User6).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<SOD>(entity =>
        {
            entity.ToTable("NVLT_SOD", tb =>
            {
                tb.HasTrigger("MSmerge_del_E05BA226F2524354A3C3A9DB850ACFEA");
                tb.HasTrigger("MSmerge_ins_E05BA226F2524354A3C3A9DB850ACFEA");
                tb.HasTrigger("MSmerge_upd_E05BA226F2524354A3C3A9DB850ACFEA");
                tb.HasTrigger("tr_nvlt_sod_delete");
                tb.HasTrigger("tr_nvlt_sod_insert");
                tb.HasTrigger("tr_nvlt_sod_update");
            });

            entity.HasIndex(e => new { e.Style, e.Color }, "IDX_NVLT_SOD").HasFillFactor(80);

            entity.HasIndex(e => new { e.OrderNo, e.Style, e.Color }, "IX_NVLT_SOD").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.OrderNo }, "IX_NVLT_SOD_1").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Warehouse, e.Status }, "IX_NVLT_SOD_2").HasFillFactor(80);

            entity.HasIndex(e => new { e.OrderNo, e.Status, e.Color, e.Id }, "IX_NVLT_SOD_3")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Id, "IX_NVLT_SOD_ID").HasFillFactor(80);

            entity.HasIndex(e => e.Id, "IX_NVLT_SOD_ID_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Line, "IX_NVLT_SOD_Line").HasFillFactor(80);

            entity.HasIndex(e => e.OrderNo, "IX_NVLT_SOD_ORD")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.PoNo, "IX_NVLT_SOD_PONO")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Season, "IX_NVLT_SOD_SEASON").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "IX_NVLT_SOD_STYLECOLOR").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Warehouse, e.OrderNo, e.Status }, "IX_NVLT_SOD_scwos").HasFillFactor(80);

            entity.HasIndex(e => new { e.Status, e.Style, e.Color, e.Id, e.OrderNo }, "_dta_index_NVLT_SOD_9_2071678428__K7_K3_K4_K53_K1_6_43_44_45").HasFillFactor(80);

            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Bundle).IsFixedLength();
            entity.Property(e => e.CancelReason).IsFixedLength();
            entity.Property(e => e.CustomerC).IsFixedLength();
            entity.Property(e => e.CustomerS).IsFixedLength();
            entity.Property(e => e.PpApproval).IsFixedLength();
            entity.Property(e => e.Promotion).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Salesrep1).IsFixedLength();
            entity.Property(e => e.Salesrep2).IsFixedLength();
            entity.Property(e => e.Season).IsFixedLength();
            entity.Property(e => e.SoftWipAlloc).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.SubDivision).IsFixedLength();
            entity.Property(e => e.SystemUpdated).IsFixedLength();
            entity.Property(e => e.TopApproval).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<SosH>(entity =>
        {
            entity.ToTable("NVLT_SOSH", tb =>
            {
                tb.HasTrigger("MSmerge_del_D0D160A6A62548C0B8B1E0AF49F93548");
                tb.HasTrigger("MSmerge_ins_D0D160A6A62548C0B8B1E0AF49F93548");
                tb.HasTrigger("MSmerge_upd_D0D160A6A62548C0B8B1E0AF49F93548");
                tb.HasTrigger("tr_nvlt_sosh_delete");
                tb.HasTrigger("tr_nvlt_sosh_insert");
                tb.HasTrigger("tr_nvlt_sosh_update");
            });

            entity.HasIndex(e => e.CustomerPo, "IX_NVLT_SOSH_CustomerPO").HasFillFactor(80);

            entity.HasIndex(e => e.MastCartonno, "IX_NVLT_SOSH_MSTCRTNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.PaymentCode, "IX_NVLT_SOSH_PMTC").HasFillFactor(80);

            entity.HasIndex(e => e.Sosno, "IX_NVLT_SOSH_SOSNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.ShipTo, "IX_NVLT_SOSH_Shipto").HasFillFactor(80);

            entity.Property(e => e.Sosno).ValueGeneratedNever();
            entity.Property(e => e.Bolno).IsFixedLength();
            entity.Property(e => e.CrcdYn).IsFixedLength();
            entity.Property(e => e.CreateUser).IsFixedLength();
            entity.Property(e => e.CustomerPo).IsFixedLength();
            entity.Property(e => e.Dc).IsFixedLength();
            entity.Property(e => e.MainInMc).IsFixedLength();
            entity.Property(e => e.MemoCode).IsFixedLength();
            entity.Property(e => e.PaymentCode).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Rti).IsFixedLength();
            entity.Property(e => e.SalesRep1).IsFixedLength();
            entity.Property(e => e.SalesRep2).IsFixedLength();
            entity.Property(e => e.Salesrep3).IsFixedLength();
            entity.Property(e => e.Salesrep4).IsFixedLength();
            entity.Property(e => e.Salesrep5).IsFixedLength();
            entity.Property(e => e.ShipToStore).IsFixedLength();
            entity.Property(e => e.ShipVia).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.Taxcode1).IsFixedLength();
            entity.Property(e => e.Taxcode2).IsFixedLength();
            entity.Property(e => e.Term).IsFixedLength();
            entity.Property(e => e.TrackingNo).IsFixedLength();
            entity.Property(e => e.UpdateUser).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<SosD>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("NVLT_SOSD", tb =>
            {
                tb.HasTrigger("MSmerge_del_4D00C4D7570D472B93227E672B8CB809");
                tb.HasTrigger("MSmerge_ins_4D00C4D7570D472B93227E672B8CB809");
                tb.HasTrigger("MSmerge_upd_4D00C4D7570D472B93227E672B8CB809");
                tb.HasTrigger("tr_nvlt_sosd_delete");
                tb.HasTrigger("tr_nvlt_sosd_insert");
                tb.HasTrigger("tr_nvlt_sosd_update");
            });

            entity.HasIndex(e => new { e.Style, e.Color, e.Warehouse, e.Status }, "IX_NVLT_SOSD").HasFillFactor(80);

            entity.HasIndex(e => e.Pickno, "IX_NVLT_SOSD_1")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Sosno, e.Line }, "IX_NVLT_SOSD_2")
                .IsClustered()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Pickno, "IX_NVLT_SOSD_PICKNO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Status }, "IX_NVLT_SOSD_SCS").HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "IX_NVLT_SOSD_SODID").HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "IX_NVLT_SOSD_SODID_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => e.OrderNo, "IX_NVLT_SOSD_SONO").HasFillFactor(80);

            entity.HasIndex(e => e.Sosno, "IX_NVLT_SOSD_SOSNO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Sosno, e.Style, e.Color }, "IX_NVLT_SOSD_SOSNOSTYLECOLOR").HasFillFactor(80);

            entity.HasIndex(e => e.Sosno, "IX_NVLT_SOSD_SOSNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "IX_NVLT_SOSD_STYLECOLOR").HasFillFactor(80);

            entity.HasIndex(e => e.Sodid, "_dta_index_NVLT_SOSD_9_1477580302__K72_43").HasFillFactor(80);

            entity.HasIndex(e => new { e.InvoiceNo, e.Pickno }, "idx_Nonclustered_NVLT_SOSD_invoiceNO_pickno").HasFillFactor(80);

            entity.Property(e => e.Bundle).IsFixedLength();
            entity.Property(e => e.CancelReason).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.Promotion).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Season).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<ScanPackH>(entity =>
        {
            entity.HasKey(e => e.Spno).HasName("PK_NVLT_SCANPACKH");

            entity.ToTable("NVLT_ScanPackH", tb =>
            {
                tb.HasTrigger("MSmerge_del_5A7D7491C59F485CA393AE1DF805A2C8");
                tb.HasTrigger("MSmerge_ins_5A7D7491C59F485CA393AE1DF805A2C8");
                tb.HasTrigger("MSmerge_upd_5A7D7491C59F485CA393AE1DF805A2C8");
                tb.HasTrigger("tr_nvlt_scanpackh_delete");
                tb.HasTrigger("tr_nvlt_scanpackh_insert");
                tb.HasTrigger("tr_nvlt_scanpackh_update");
            });

            entity.HasIndex(e => e.Pickno, "IX_NVLT_ScanPackH_PICKNO")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Sosno, "IX_NVLT_ScanPackH_SOSNO")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Sosno, "IX_NVLT_ScanPackH_SOSNO_DESC")
                .IsDescending()
                .HasFillFactor(80);

            entity.Property(e => e.Spno).ValueGeneratedNever();
            entity.Property(e => e.CreateUser).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Rti).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.UpdateUser).IsFixedLength();
            entity.Property(e => e.Warehouse).IsFixedLength();
        });

        modelBuilder.Entity<ScanPackBoxH>(entity =>
        {
            entity.HasKey(e => new { e.Spno, e.Boxno }).HasName("PK_NVLT_SCANPACK_BOXH");

            entity.ToTable("NVLT_ScanPack_BoxH", tb =>
            {
                tb.HasTrigger("MSmerge_del_8339DF5718364526B19F08FF5881755E");
                tb.HasTrigger("MSmerge_ins_8339DF5718364526B19F08FF5881755E");
                tb.HasTrigger("MSmerge_upd_8339DF5718364526B19F08FF5881755E");
                tb.HasTrigger("tr_nvlt_scanpack_boxh_delete");
                tb.HasTrigger("tr_nvlt_scanpack_boxh_insert");
                tb.HasTrigger("tr_nvlt_scanpack_boxh_update");
            });

            entity.HasIndex(e => new { e.Spno, e.Boxno }, "IX_NVLT_ScanPack_BoxH_SPNO_DESC_BOXNO_ASC")
                .IsDescending(true, false)
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Pickno, e.Sono }, "IX_NVLT_ScanPack_BoxH_pickno").HasFillFactor(80);

            entity.HasIndex(e => e.Ucc128no, "IX_ScanPack_BoxH_UCC128")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Boxtype).IsFixedLength();
            entity.Property(e => e.Customer).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Ucc128no).IsFixedLength();
        });

        modelBuilder.Entity<ScanPackBoxD>(entity =>
        {
            entity.HasKey(e => new { e.Spno, e.Boxno, e.Style, e.Color, e.Id }).HasName("PK_NVLT_SCANPACK_BOXD");

            entity.ToTable("NVLT_ScanPack_boxD", tb =>
            {
                tb.HasTrigger("MSmerge_del_0A464C84D06C49AA8B9389918E951EC3");
                tb.HasTrigger("MSmerge_ins_0A464C84D06C49AA8B9389918E951EC3");
                tb.HasTrigger("MSmerge_upd_0A464C84D06C49AA8B9389918E951EC3");
                tb.HasTrigger("tr_nvlt_scanpack_boxd_delete");
                tb.HasTrigger("tr_nvlt_scanpack_boxd_insert");
                tb.HasTrigger("tr_nvlt_scanpack_boxd_update");
            });

            entity.HasIndex(e => e.Sosno, "IX_NVLT_ScanPack_boxD_SOSNO").HasFillFactor(80);

            entity.HasIndex(e => new { e.Spno, e.Boxno }, "IX_NVLT_ScanPack_boxD_SPNO_BOXNO_DESC")
                .IsDescending(true, false)
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Pickno, e.Spno }, "IX_NVLT_ScanPack_boxD_pickno").HasFillFactor(80);

            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
        });

        modelBuilder.Entity<StyleColor>(entity =>
        {
            entity.HasKey(e => new { e.Style, e.Color }).HasName("PK_NVLT_STYLECOLOR");

            entity.ToTable("NVLT_styleColor", tb =>
            {
                tb.HasTrigger("MSmerge_del_3C46FDC2A52A4B6BA75B9343AF3F17F3");
                tb.HasTrigger("MSmerge_ins_3C46FDC2A52A4B6BA75B9343AF3F17F3");
                tb.HasTrigger("MSmerge_upd_3C46FDC2A52A4B6BA75B9343AF3F17F3");
                tb.HasTrigger("TR_NVLT_STYLECOLOR_DELETE");
                tb.HasTrigger("TR_NVLT_STYLECOLOR_UPDATE");
                tb.HasTrigger("tr_nvlt_stylecolor_insert");
            });

            entity.HasIndex(e => new { e.Division, e.Season, e.Style, e.Color, e.Type }, "IX_NVLT_ots").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Type }, "IX_NVLT_styleColoType").HasFillFactor(80);

            entity.HasIndex(e => new { e.Division, e.Season, e.Style, e.Color, e.SizeCat, e.Type, e.Status }, "IX_NVLT_styleColor_ATS").HasFillFactor(80);

            entity.HasIndex(e => e.Color, "IX_NVLT_styleColor_Color").HasFillFactor(80);

            entity.HasIndex(e => e.Division, "IX_NVLT_styleColor_Division").HasFillFactor(80);

            entity.HasIndex(e => e.FabricType, "IX_NVLT_styleColor_Fabrictype").HasFillFactor(80);

            entity.HasIndex(e => e.ImpCat, "IX_NVLT_styleColor_ImpCat").HasFillFactor(80);

            entity.HasIndex(e => e.SizeCat, "IX_NVLT_styleColor_Size").HasFillFactor(80);

            entity.HasIndex(e => e.Style, "IX_NVLT_styleColor_Style").HasFillFactor(80);

            entity.HasIndex(e => new { e.Division, e.Season, e.Style, e.Color }, "IX_NVLT_styleColor_divseason").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color, e.Price1, e.Season, e.Division, e.Grp, e.SizeCat, e.Descript }, "IX_NVLT_styleColor_ots2").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "IX_NVLT_styleColor_stylecolor").HasFillFactor(80);

            entity.HasIndex(e => new { e.Style, e.Color }, "_dta_index_NVLT_styleColor_9_663673412__K1_K2_105").HasFillFactor(80);

            entity.Property(e => e.Style).IsFixedLength();
            entity.Property(e => e.Color).IsFixedLength();
            entity.Property(e => e.Active).IsFixedLength();
            entity.Property(e => e.AsRaw).IsFixedLength();
            entity.Property(e => e.Body).IsFixedLength();
            entity.Property(e => e.Bundle).IsFixedLength();
            entity.Property(e => e.Category).IsFixedLength();
            entity.Property(e => e.Currency1).IsFixedLength();
            entity.Property(e => e.Currency2).IsFixedLength();
            entity.Property(e => e.Currency3).IsFixedLength();
            entity.Property(e => e.Customer).IsFixedLength();
            entity.Property(e => e.DefBoxType).IsFixedLength();
            entity.Property(e => e.Designer).IsFixedLength();
            entity.Property(e => e.Division).IsFixedLength();
            entity.Property(e => e.DoNotAllocate).IsFixedLength();
            entity.Property(e => e.DoNotInvoice).IsFixedLength();
            entity.Property(e => e.DoNotPick).IsFixedLength();
            entity.Property(e => e.DoNotScanpack).IsFixedLength();
            entity.Property(e => e.Fabcontent).IsFixedLength();
            entity.Property(e => e.FabricType).IsFixedLength();
            entity.Property(e => e.Grp).IsFixedLength();
            entity.Property(e => e.HsTariffno).IsFixedLength();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.IgnorePriceRule).IsFixedLength();
            entity.Property(e => e.ImpCat).IsFixedLength();
            entity.Property(e => e.Location).IsFixedLength();
            entity.Property(e => e.Lot).IsFixedLength();
            entity.Property(e => e.Nafta)
                .HasDefaultValue("N")
                .IsFixedLength();
            entity.Property(e => e.NoneInventory).IsFixedLength();
            entity.Property(e => e.PackChk).IsFixedLength();
            entity.Property(e => e.PackSizecat).IsFixedLength();
            entity.Property(e => e.Processtype).IsFixedLength();
            entity.Property(e => e.QbTranfer).IsFixedLength();
            entity.Property(e => e.RawMatType).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Season).IsFixedLength();
            entity.Property(e => e.Send846File).IsFixedLength();
            entity.Property(e => e.SizeCat).IsFixedLength();
            entity.Property(e => e.SmallBoxType).IsFixedLength();
            entity.Property(e => e.Status).IsFixedLength();
            entity.Property(e => e.SubColor).IsFixedLength();
            entity.Property(e => e.SubStyle).IsFixedLength();
            entity.Property(e => e.Subcategory).IsFixedLength();
            entity.Property(e => e.Subdivision).IsFixedLength();
            entity.Property(e => e.Type).IsFixedLength();
            entity.Property(e => e.Uom).IsFixedLength();
            entity.Property(e => e.Uom1).IsFixedLength();
            entity.Property(e => e.Uom2).IsFixedLength();
            entity.Property(e => e.Uom3).IsFixedLength();
            entity.Property(e => e.UpdateUser).IsFixedLength();
            entity.Property(e => e.UserName).IsFixedLength();
            entity.Property(e => e.VendDesign1).IsFixedLength();
            entity.Property(e => e.VendDesign2).IsFixedLength();
            entity.Property(e => e.VendDesign3).IsFixedLength();
            entity.Property(e => e.Vendor1).IsFixedLength();
            entity.Property(e => e.Vendor2).IsFixedLength();
            entity.Property(e => e.Vendor3).IsFixedLength();
            entity.Property(e => e.VendorColor1).IsFixedLength();
            entity.Property(e => e.VendorColor2).IsFixedLength();
            entity.Property(e => e.VendorColor3).IsFixedLength();
            entity.Property(e => e.VendorPart1).IsFixedLength();
            entity.Property(e => e.VendorPart2).IsFixedLength();
            entity.Property(e => e.VendorPart3).IsFixedLength();
            entity.Property(e => e.VendorPartNo).IsFixedLength();

            entity.HasOne(d => d.Size).WithMany(p => p.StyleColors)
                .HasForeignKey(b => b.SizeCat);
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PK_NVLT_SIZE");

            entity.ToTable("NVLT_size", tb =>
            {
                tb.HasTrigger("MSmerge_del_E3F6D64EF40742FC8BD76EB47AE0500F");
                tb.HasTrigger("MSmerge_ins_E3F6D64EF40742FC8BD76EB47AE0500F");
                tb.HasTrigger("MSmerge_upd_E3F6D64EF40742FC8BD76EB47AE0500F");
                tb.HasTrigger("tr_nvlt_size_count");
            });

            entity.Property(e => e.Code).IsFixedLength();
            entity.Property(e => e.Nrf1).IsFixedLength();
            entity.Property(e => e.Nrf10).IsFixedLength();
            entity.Property(e => e.Nrf11).IsFixedLength();
            entity.Property(e => e.Nrf12).IsFixedLength();
            entity.Property(e => e.Nrf13).IsFixedLength();
            entity.Property(e => e.Nrf14).IsFixedLength();
            entity.Property(e => e.Nrf15).IsFixedLength();
            entity.Property(e => e.Nrf2).IsFixedLength();
            entity.Property(e => e.Nrf3).IsFixedLength();
            entity.Property(e => e.Nrf4).IsFixedLength();
            entity.Property(e => e.Nrf5).IsFixedLength();
            entity.Property(e => e.Nrf6).IsFixedLength();
            entity.Property(e => e.Nrf7).IsFixedLength();
            entity.Property(e => e.Nrf8).IsFixedLength();
            entity.Property(e => e.Nrf9).IsFixedLength();
            entity.Property(e => e.Rowguid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.SampleSize).IsFixedLength();
            entity.Property(e => e.Size1).IsFixedLength();
            entity.Property(e => e.Size10).IsFixedLength();
            entity.Property(e => e.Size11).IsFixedLength();
            entity.Property(e => e.Size12).IsFixedLength();
            entity.Property(e => e.Size13).IsFixedLength();
            entity.Property(e => e.Size14).IsFixedLength();
            entity.Property(e => e.Size15).IsFixedLength();
            entity.Property(e => e.Size16).IsFixedLength();
            entity.Property(e => e.Size17).IsFixedLength();
            entity.Property(e => e.Size18).IsFixedLength();
            entity.Property(e => e.Size19).IsFixedLength();
            entity.Property(e => e.Size2).IsFixedLength();
            entity.Property(e => e.Size20).IsFixedLength();
            entity.Property(e => e.Size21).IsFixedLength();
            entity.Property(e => e.Size22).IsFixedLength();
            entity.Property(e => e.Size23).IsFixedLength();
            entity.Property(e => e.Size24).IsFixedLength();
            entity.Property(e => e.Size25).IsFixedLength();
            entity.Property(e => e.Size26).IsFixedLength();
            entity.Property(e => e.Size27).IsFixedLength();
            entity.Property(e => e.Size28).IsFixedLength();
            entity.Property(e => e.Size29).IsFixedLength();
            entity.Property(e => e.Size3).IsFixedLength();
            entity.Property(e => e.Size30).IsFixedLength();
            entity.Property(e => e.Size4).IsFixedLength();
            entity.Property(e => e.Size5).IsFixedLength();
            entity.Property(e => e.Size6).IsFixedLength();
            entity.Property(e => e.Size7).IsFixedLength();
            entity.Property(e => e.Size8).IsFixedLength();
            entity.Property(e => e.Size9).IsFixedLength();
          
        });

        
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}