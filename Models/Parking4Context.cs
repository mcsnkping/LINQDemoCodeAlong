using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LINQDemo.Models;

public partial class Parking4Context : DbContext
{
    public Parking4Context()
    {
    }

    public Parking4Context(DbContextOptions<Parking4Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Car> Cars { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<ParkingHouse> ParkingHouses { get; set; }

    public virtual DbSet<ParkingSlot> ParkingSlots { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLExpress01;Database=Parking4;Trusted_Connection=True;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cars__3214EC071D285610");

            entity.HasIndex(e => e.Plate, "UQ__Cars__830E47DC922312E9").IsUnique();

            entity.Property(e => e.Color).HasMaxLength(25);
            entity.Property(e => e.Make).HasMaxLength(50);
            entity.Property(e => e.Plate).HasMaxLength(6);

            entity.HasOne(d => d.ParkingSlot).WithMany(p => p.Cars)
                .HasForeignKey(d => d.ParkingSlotId)
                .HasConstraintName("FK_ParkingSlotsCar");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC07F5CA0650");

            entity.Property(e => e.CityName).HasMaxLength(255);
        });

        modelBuilder.Entity<ParkingHouse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ParkingH__3214EC07DC7DF470");

            entity.Property(e => e.HouseName).HasMaxLength(255);

            entity.HasOne(d => d.City).WithMany(p => p.ParkingHouses)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK_CityParkingHouse");
        });

        modelBuilder.Entity<ParkingSlot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ParkingS__3214EC07F76C52BF");

            entity.HasOne(d => d.ParkingHouse).WithMany(p => p.ParkingSlots)
                .HasForeignKey(d => d.ParkingHouseId)
                .HasConstraintName("FK_ParkingHouseSlot");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TEST");

            entity.Property(e => e.Test1).HasColumnName("Test");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
