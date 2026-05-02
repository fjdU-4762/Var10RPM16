using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WarehouseRPM16.Models;

public partial class WarehouseSystemContext : DbContext
{
    public WarehouseSystemContext()
    {
    }

    public WarehouseSystemContext(DbContextOptions<WarehouseSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Supply> Supplies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=WarehouseSystem;Trusted_Connection=True;Encrypt=false;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supply>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Supplies__3214EC073E65827E");

            entity.HasIndex(e => e.PartColor, "IX_Supplies_PartColor");

            entity.HasIndex(e => e.StorageCity, "IX_Supplies_StorageCity");

            entity.HasIndex(e => e.SupplierCity, "IX_Supplies_SupplierCity");

            entity.HasIndex(e => e.SupplierNumber, "IX_Supplies_SupplierNumber");

            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.MiddleName).HasMaxLength(100);
            entity.Property(e => e.PartColor).HasMaxLength(50);
            entity.Property(e => e.PartName).HasMaxLength(100);
            entity.Property(e => e.PartWeight).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.StorageCity).HasMaxLength(100);
            entity.Property(e => e.SupplierCity).HasMaxLength(100);
            entity.Property(e => e.SupplierNumber).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
