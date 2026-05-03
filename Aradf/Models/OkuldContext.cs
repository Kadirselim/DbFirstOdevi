using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Aradf.Models;

public partial class OkuldContext : DbContext
{
    public OkuldContext()
    {
    }

    public OkuldContext(DbContextOptions<OkuldContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ogrencid> Ogrencids { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-QVRVG6I\\SQLEXPRESS;Database=Okuld;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ogrencid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ogrencid__3214EC074852AD7F");

            entity.ToTable("Ogrencid");

            entity.Property(e => e.Ad).HasMaxLength(50);
            entity.Property(e => e.Soyad).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
