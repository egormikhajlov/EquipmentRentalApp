using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRentalApp.Models;

public partial class Db30528Context : DbContext
{
    public Db30528Context()
    {
    }

    public Db30528Context(DbContextOptions<Db30528Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AvailableEquipment> AvailableEquipments { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Damage> Damages { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<EquipmentType> EquipmentTypes { get; set; }

    public virtual DbSet<EquipmentUsageReport> EquipmentUsageReports { get; set; }

    public virtual DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }

    public virtual DbSet<RentalContract> RentalContracts { get; set; }

    public virtual DbSet<RentalContractsDetail> RentalContractsDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=db27076.public.databaseasp.net; Database=db27076; User Id=db27076; Password=9d!A#Tq7p5W+; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AvailableEquipment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AvailableEquipment");

            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.DailyRentalCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EquipmentType).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clients__3214EC07D12CA8B5");

            entity.Property(e => e.Contacts).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Damage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Damages__3214EC078175A254");

            entity.Property(e => e.CompensationStatus).HasMaxLength(50);
            entity.Property(e => e.DamageCost).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Contract).WithMany(p => p.Damages)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Damages__Contrac__4F7CD00D");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Equipmen__3214EC07E897EEA9");

            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.DailyRentalCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Type).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Equipment__TypeI__3D5E1FD2");
        });

        modelBuilder.Entity<EquipmentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Equipmen__3214EC07DE783634");

            entity.HasIndex(e => e.Name, "UQ__Equipmen__737584F61AB3B5CD").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<EquipmentUsageReport>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("EquipmentUsageReport");

            entity.Property(e => e.EquipmentName).HasMaxLength(201);
            entity.Property(e => e.EquipmentType).HasMaxLength(100);
        });

        modelBuilder.Entity<MaintenanceSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Maintena__3214EC07852FDFCB");

            entity.ToTable("MaintenanceSchedule");

            entity.HasOne(d => d.Equipment).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Maintenan__Equip__4AB81AF0");
        });

        modelBuilder.Entity<RentalContract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RentalCo__3214EC072AEE8930");

            entity.Property(e => e.Cost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Deposit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Client).WithMany(p => p.RentalContracts)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RentalCon__Clien__45F365D3");

            entity.HasOne(d => d.Equipment).WithMany(p => p.RentalContracts)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RentalCon__Equip__46E78A0C");
        });

        modelBuilder.Entity<RentalContractsDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RentalContractsDetails");

            entity.Property(e => e.ClientName).HasMaxLength(255);
            entity.Property(e => e.Cost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Deposit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EquipmentName).HasMaxLength(201);
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
