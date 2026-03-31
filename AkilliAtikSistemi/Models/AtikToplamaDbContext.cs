using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Models;

public partial class AtikToplamaDbContext : DbContext
{
    public AtikToplamaDbContext()
    {
    }

    public AtikToplamaDbContext(DbContextOptions<AtikToplamaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Araclar> Araclars { get; set; }

    public virtual DbSet<Bolgeler> Bolgelers { get; set; }

    public virtual DbSet<Konteynerler> Konteynerlers { get; set; }

    public virtual DbSet<Personeller> Personellers { get; set; }

    public virtual DbSet<RotaDetay> RotaDetays { get; set; }

    public virtual DbSet<Rotalar> Rotalars { get; set; }

    public virtual DbSet<VwAcilToplanacakKonteynerler> VwAcilToplanacakKonteynerlers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=AtikToplamaDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Araclar>(entity =>
        {
            entity.HasKey(e => e.AracId).HasName("PK__Araclar__1E09A83086CA760C");

            entity.ToTable("Araclar");

            entity.HasIndex(e => e.Plaka, "UQ__Araclar__830E30F784C18C21").IsUnique();

            entity.Property(e => e.AracId).HasColumnName("AracID");
            entity.Property(e => e.AktifMi).HasDefaultValue(true);
            entity.Property(e => e.Plaka)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Bolgeler>(entity =>
        {
            entity.HasKey(e => e.BolgeId).HasName("PK__Bolgeler__15A91732F8FF5512");

            entity.ToTable("Bolgeler");

            entity.Property(e => e.BolgeId).HasColumnName("BolgeID");
            entity.Property(e => e.BolgeAdi).HasMaxLength(100);
            entity.Property(e => e.PostaKodu)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Konteynerler>(entity =>
        {
            entity.HasKey(e => e.KonteynerId).HasName("PK__Konteyne__FAB7EB2CB4E28FA7");

            entity.ToTable("Konteynerler");

            entity.Property(e => e.KonteynerId).HasColumnName("KonteynerID");
            entity.Property(e => e.BolgeId).HasColumnName("BolgeID");
            entity.Property(e => e.DolulukOrani).HasDefaultValue((byte)0);
            entity.Property(e => e.Kapasite).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.KordinatX)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.KordinatY)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SonBosaltilmaTarihi).HasColumnType("datetime");

            entity.HasOne(d => d.Bolge).WithMany(p => p.Konteynerlers)
                .HasForeignKey(d => d.BolgeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Konteyner_Bolge");
        });

        modelBuilder.Entity<Personeller>(entity =>
        {
            entity.HasKey(e => e.PersonelId).HasName("PK__Personel__0F0C575144649541");

            entity.ToTable("Personeller");

            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");
            entity.Property(e => e.Ad).HasMaxLength(50);
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Şoför");
            entity.Property(e => e.Soyad).HasMaxLength(50);
            entity.Property(e => e.Telefon)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RotaDetay>(entity =>
        {
            entity.HasKey(e => e.RotaDetayId).HasName("PK__RotaDeta__18DD8BAF688320AB");

            entity.ToTable("RotaDetay");

            entity.Property(e => e.RotaDetayId).HasColumnName("RotaDetayID");
            entity.Property(e => e.KonteynerId).HasColumnName("KonteynerID");
            entity.Property(e => e.RotaId).HasColumnName("RotaID");
            entity.Property(e => e.ToplandiMi).HasDefaultValue(false);

            entity.HasOne(d => d.Konteyner).WithMany(p => p.RotaDetays)
                .HasForeignKey(d => d.KonteynerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detay_Konteyner");

            entity.HasOne(d => d.Rota).WithMany(p => p.RotaDetays)
                .HasForeignKey(d => d.RotaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detay_Rota");
        });

        modelBuilder.Entity<Rotalar>(entity =>
        {
            entity.HasKey(e => e.RotaId).HasName("PK__Rotalar__C77208DF8172B344");

            entity.ToTable("Rotalar", tb => tb.HasTrigger("trg_RotaTamamlandigindaCopleriBosalt"));

            entity.Property(e => e.RotaId).HasColumnName("RotaID");
            entity.Property(e => e.AracId).HasColumnName("AracID");
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Planlandı");
            entity.Property(e => e.PersonelId).HasColumnName("PersonelID");

            entity.HasOne(d => d.Arac).WithMany(p => p.Rotalars)
                .HasForeignKey(d => d.AracId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rota_Arac");

            entity.HasOne(d => d.Personel).WithMany(p => p.Rotalars)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rota_Personel");
        });

        modelBuilder.Entity<VwAcilToplanacakKonteynerler>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_AcilToplanacakKonteynerler");

            entity.Property(e => e.Kapasite).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.KonteynerId).HasColumnName("KonteynerID");
            entity.Property(e => e.KordinatX)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.KordinatY)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Mahalle).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
