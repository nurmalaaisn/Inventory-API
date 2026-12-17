using Microsoft.EntityFrameworkCore;
using InventoryApi.Models;

namespace InventoryApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Model Inventory
    public DbSet<Produk> Produks => Set<Produk>();
    public DbSet<Gudang> Gudang => Set<Gudang>();
    public DbSet<Kategori> Kategoris => Set<Kategori>();
    public DbSet<User> Users => Set<User>();

    // Model POS
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionDetail> TransactionDetails => Set<TransactionDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // INVENTORY CONFIGURATION
        // =========================

        modelBuilder.Entity<Produk>(entity =>
        {
            entity.HasIndex(p => p.NamaProduk)
                .IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Produks_Harga_Positive",
                    "\"Harga\" > 0"
                );

                table.HasCheckConstraint(
                    "CK_Produks_Stok_NonNegative",
                    "\"Stok\" >= 0"
                );
            });
        });

        modelBuilder.Entity<Gudang>()
            .HasMany(g => g.Produks)
            .WithOne(p => p.Gudang)
            .HasForeignKey(p => p.GudangId);

        modelBuilder.Entity<Produk>()
            .HasMany(p => p.Kategoris)
            .WithMany(k => k.Produks)
            .UsingEntity(j => j.ToTable("ProdukKategori"));

        // =========================
        // POS CONFIGURATION
        // =========================

        // Relasi Transaction dengan User
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.User)
            .WithMany(u => u.Transactions)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relasi Transaction dengan TransactionDetail
        modelBuilder.Entity<Transaction>()
            .HasMany(t => t.Details)
            .WithOne(d => d.Transaction)
            .HasForeignKey(d => d.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relasi TransactionDetail dengan Produk
        modelBuilder.Entity<TransactionDetail>()
            .HasOne(d => d.Produk)
            .WithMany()
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Presisi angka desimal
        modelBuilder.Entity<Transaction>()
            .Property(t => t.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionDetail>()
            .Property(d => d.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionDetail>()
            .Property(d => d.SubTotal)
            .HasPrecision(18, 2);
    }
}
