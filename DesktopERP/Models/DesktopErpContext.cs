using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DesktopERP.Models;

public partial class DesktopErpContext : DbContext
{
    public DesktopErpContext()
    {
    }

    public DesktopErpContext(DbContextOptions<DesktopErpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BranchMaster> BranchMasters { get; set; }

    public virtual DbSet<CompanyMaster> CompanyMasters { get; set; }

    public virtual DbSet<ItemMaster> ItemMasters { get; set; }

    public virtual DbSet<LedgerMaster> LedgerMasters { get; set; }

    public virtual DbSet<LedgerTransaction> LedgerTransactions { get; set; }

    public virtual DbSet<PartyMaster> PartyMasters { get; set; }

    public virtual DbSet<PaymentMaster> PaymentMasters { get; set; }

    public virtual DbSet<ReceiptMaster> ReceiptMasters { get; set; }

    public virtual DbSet<SalesInvoiceItemMaster> SalesInvoiceItemMasters { get; set; }

    public virtual DbSet<SalesInvoiceMaster> SalesInvoiceMasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Desktop_ERP;Trusted_Connection=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BranchMaster>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("PK__BranchMa__A1682FC54B676766");

            entity.ToTable("BranchMaster");

            entity.Property(e => e.BranchName).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithMany(p => p.BranchMasters)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BranchMas__Compa__3B75D760");
        });

        modelBuilder.Entity<CompanyMaster>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__CompanyM__2D971CACE64C6F37");

            entity.ToTable("CompanyMaster");

            entity.HasIndex(e => e.CompanyName, "UQ__CompanyM__9BCE05DC1C6FCE5C").IsUnique();

            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.Gstin)
                .HasMaxLength(15)
                .HasColumnName("GSTIN");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ItemMaster>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__ItemMast__727E838BB75EE439");

            entity.ToTable("ItemMaster");

            entity.Property(e => e.Gstpercent)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("GSTPercent");
            entity.Property(e => e.Hsncode)
                .HasMaxLength(20)
                .HasColumnName("HSNCode");
            entity.Property(e => e.ItemName).HasMaxLength(200);
            entity.Property(e => e.SaleRate).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StockQty).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<LedgerMaster>(entity =>
        {
            entity.HasKey(e => e.LedgerId).HasName("PK__LedgerMa__AE70E0CF3C2A2F35");

            entity.ToTable("LedgerMaster");

            entity.Property(e => e.LedgerName).HasMaxLength(100);
            entity.Property(e => e.LedgerType).HasMaxLength(70);

            entity.HasOne(d => d.Party).WithMany(p => p.LedgerMasters)
                .HasForeignKey(d => d.PartyId)
                .HasConstraintName("FK_LedgerMaster_PartyMaster");
        });

        modelBuilder.Entity<LedgerTransaction>(entity =>
        {
            entity.HasKey(e => e.TranId).HasName("PK__LedgerTr__F70897C950B9D389");

            entity.ToTable("LedgerTransaction");

            entity.Property(e => e.Credit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Debit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RefNo).HasMaxLength(40);

            entity.HasOne(d => d.Ledger).WithMany(p => p.LedgerTransactions)
                .HasForeignKey(d => d.LedgerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LedgerTra__Ledge__45F365D3");
        });

        modelBuilder.Entity<PartyMaster>(entity =>
        {
            entity.HasKey(e => e.PartyId).HasName("PK__PartyMas__1640CD33A93575BF");

            entity.ToTable("PartyMaster");

            entity.HasIndex(e => e.PartyName, "UQ__PartyMas__A9C8863208DC8FBE").IsUnique();

            entity.Property(e => e.Gstin)
                .HasMaxLength(15)
                .HasColumnName("GSTIN");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PartyName).HasMaxLength(200);
            entity.Property(e => e.PartyType).HasMaxLength(20);
        });

        modelBuilder.Entity<PaymentMaster>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__PaymentM__9B556A38A5DA325E");

            entity.ToTable("PaymentMaster");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RefNo).HasMaxLength(60);
        });

        modelBuilder.Entity<ReceiptMaster>(entity =>
        {
            entity.HasKey(e => e.ReceiptId).HasName("PK__ReceiptM__CC08C42039CA90FE");

            entity.ToTable("ReceiptMaster");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReceiptNo).HasMaxLength(50);

            entity.HasOne(d => d.Ledger).WithMany(p => p.ReceiptMasters)
                .HasForeignKey(d => d.LedgerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receipt_Ledger");

            entity.HasOne(d => d.Party).WithMany(p => p.ReceiptMasters)
                .HasForeignKey(d => d.PartyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receipt_Party");
        });

        modelBuilder.Entity<SalesInvoiceItemMaster>(entity =>
        {
            entity.HasKey(e => e.InvoiceItemId).HasName("PK__SalesInv__478FE09C2BFA6D6C");

            entity.ToTable("SalesInvoiceItemMaster");

            entity.Property(e => e.GstAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GstPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Rate).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Invoice).WithMany(p => p.SalesInvoiceItemMasters)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("FK__SalesInvo__Invoi__4CA06362");

            entity.HasOne(d => d.Item).WithMany(p => p.SalesInvoiceItemMasters)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK__SalesInvo__ItemI__4D94879B");
        });

        modelBuilder.Entity<SalesInvoiceMaster>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__SalesInv__D796AAB530772DC6");

            entity.ToTable("SalesInvoiceMaster");

            entity.Property(e => e.InvoiceNo).HasMaxLength(60);
            entity.Property(e => e.IsCancelled)
                .HasDefaultValue(false)
                .HasColumnName("isCancelled");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Party).WithMany(p => p.SalesInvoiceMasters)
                .HasForeignKey(d => d.PartyId)
                .HasConstraintName("FK__SalesInvo__Party__49C3F6B7");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
