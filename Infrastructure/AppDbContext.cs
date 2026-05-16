using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PurchaseApp.Models.Entities;

namespace PurchaseApp.Infrastructure;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Tax> Taxes => Set<Tax>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PurchaseMaster> PurchaseMasters => Set<PurchaseMaster>();
    public DbSet<PurchaseDetail> PurchaseDetails => Set<PurchaseDetail>();
    public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();
    public DbSet<SalesMaster> SalesMasters => Set<SalesMaster>();
    public DbSet<SalesDetail> SalesDetails => Set<SalesDetail>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // TABLE CONFIGURATION
        // =========================

        modelBuilder.Entity<Supplier>().ToTable("Suppliers");
        modelBuilder.Entity<Tax>().ToTable("Taxes");
        modelBuilder.Entity<Product>().ToTable("Products");
        modelBuilder.Entity<PurchaseMaster>().ToTable("PurchaseMasters");
        modelBuilder.Entity<PurchaseDetail>().ToTable("PurchaseDetails");
        modelBuilder.Entity<InventoryStock>().ToTable("InventoryStocks");
        modelBuilder.Entity<SalesMaster>().ToTable("SalesMasters");
        modelBuilder.Entity<SalesDetail>().ToTable("SalesDetails");


        // =========================
        // UNIQUE INDEXES
        // =========================

        // Unique Invoice Number
        modelBuilder.Entity<PurchaseMaster>()
            .HasIndex(x => x.InvoiceNumber)
            .IsUnique();

        // Unique Sales Invoice Number
        modelBuilder.Entity<SalesMaster>()
            .HasIndex(x => x.InvoiceNumber)
            .IsUnique();


        // Unique Product + Lot
        modelBuilder.Entity<InventoryStock>()
            .HasIndex(x => new { x.ProductId, x.LotNumber })
            .IsUnique();


        // Unique Supplier Code
        modelBuilder.Entity<Supplier>()
            .HasIndex(x => x.Code)
            .IsUnique();

        // Unique Product Code
        modelBuilder.Entity<Product>()
            .HasIndex(x => x.Code)
            .IsUnique();

        // =========================
        // RELATIONSHIPS
        // =========================

        // Product -> Tax
        modelBuilder.Entity<Product>()
            .HasOne(x => x.Tax)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.TaxId)
            .OnDelete(DeleteBehavior.Restrict);

        // PurchaseMaster -> Supplier
        modelBuilder.Entity<PurchaseMaster>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        // PurchaseDetail -> PurchaseMaster
        modelBuilder.Entity<PurchaseDetail>()
            .HasOne(x => x.PurchaseMaster)
            .WithMany(x => x.PurchaseDetails)
            .HasForeignKey(x => x.PurchaseMasterId)
            .OnDelete(DeleteBehavior.Cascade);

        // PurchaseDetail -> Product
        modelBuilder.Entity<PurchaseDetail>()
            .HasOne(x => x.Product)
            .WithMany(x => x.PurchaseDetails)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // InventoryStock -> Product
        modelBuilder.Entity<InventoryStock>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // SalesDetail -> SalesMaster
        modelBuilder.Entity<SalesDetail>()
            .HasOne(x => x.SalesMaster)
            .WithMany(x => x.SalesDetails)
            .HasForeignKey(x => x.SalesMasterId)
            .OnDelete(DeleteBehavior.Cascade);

        // SalesDetail -> Product
        modelBuilder.Entity<SalesDetail>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);


        // =========================
        // STRING CONFIGURATION
        // =========================

        modelBuilder.Entity<Supplier>()
            .Property(x => x.Code)
            .HasMaxLength(20)
            .IsRequired();

        modelBuilder.Entity<Supplier>()
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        modelBuilder.Entity<Tax>()
            .Property(x => x.TaxName)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(x => x.Code)
            .HasMaxLength(20)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(x => x.Category)
            .HasMaxLength(100);

        modelBuilder.Entity<PurchaseMaster>()
            .Property(x => x.InvoiceNumber)
            .HasMaxLength(50)
            .IsRequired();

        modelBuilder.Entity<PurchaseMaster>()
            .Property(x => x.Status)
            .HasMaxLength(10)
            .HasDefaultValue("Draft");

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.LotNumber)
            .HasMaxLength(50)
            .IsRequired();

        modelBuilder.Entity<InventoryStock>()
            .Property(x => x.LotNumber)
            .HasMaxLength(50)
            .IsRequired();

        // =========================
        // DECIMAL PRECISION
        // =========================

        // Tax
        modelBuilder.Entity<Tax>()
            .Property(x => x.Percentage)
            .HasPrecision(5, 2);

        // Product
        modelBuilder.Entity<Product>()
            .Property(x => x.CostPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(x => x.SellingPrice)
            .HasPrecision(18, 2);

        // PurchaseMaster
        modelBuilder.Entity<PurchaseMaster>()
            .Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseMaster>()
            .Property(x => x.TaxAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseMaster>()
            .Property(x => x.NetAmount)
            .HasPrecision(18, 2);

        // PurchaseDetail
        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 3);

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.Rate)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.DiscountAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.TaxPercentage)
            .HasPrecision(5, 2);

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.TaxAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.LineTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseDetail>()
            .Property(x => x.NetAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryStock>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 3);

        // SalesMaster
        modelBuilder.Entity<SalesMaster>()
            .Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SalesMaster>()
            .Property(x => x.TaxAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SalesMaster>()
            .Property(x => x.NetAmount)
            .HasPrecision(18, 2);

        // SalesDetail
        modelBuilder.Entity<SalesDetail>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 3);

        modelBuilder.Entity<SalesDetail>()
            .Property(x => x.Rate)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SalesDetail>()
            .Property(x => x.TaxPercentage)
            .HasPrecision(5, 2);

        modelBuilder.Entity<SalesDetail>()
            .Property(x => x.TaxAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SalesDetail>()
            .Property(x => x.LineTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SalesDetail>()
            .Property(x => x.NetAmount)
            .HasPrecision(18, 2);


        // =========================
        // DEFAULT VALUES
        // =========================

        modelBuilder.Entity<Supplier>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Tax>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Product>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Product>()
            .Property(x => x.IsLotTracking)
            .HasDefaultValue(true);

        modelBuilder.Entity<Tax>()
            .Property(x => x.IsCompound)
            .HasDefaultValue(false);

        modelBuilder.Entity<InventoryStock>()
            .Property(x => x.LastUpdated)
            .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<PurchaseMaster>()
            .Property(x => x.CreatedDate)
            .HasDefaultValueSql("GETDATE()");
    }
}