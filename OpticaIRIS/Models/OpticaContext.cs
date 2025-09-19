using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OpticaIRIS.Models;

public partial class OpticaContext : DbContext
{
    public OpticaContext()
    {
    }

    public OpticaContext(DbContextOptions<OpticaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Lente> Lente { get; set; }

    public virtual DbSet<Ojo> Ojo { get; set; }

    public virtual DbSet<Paciente> Paciente { get; set; }

    public virtual DbSet<Registro> Registro { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=root;database=optica", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.22-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Lente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lente");

            entity.HasIndex(e => e.IdRegistro, "fkIdLente_IdRegistro_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adicion)
                .HasColumnType("text")
                .HasColumnName("adicion");
            entity.Property(e => e.Cb)
                .HasColumnType("text")
                .HasColumnName("cb");
            entity.Property(e => e.Cilindrico)
                .HasColumnType("text")
                .HasColumnName("cilindrico");
            entity.Property(e => e.Dia)
                .HasColumnType("text")
                .HasColumnName("dia");
            entity.Property(e => e.Eje)
                .HasColumnType("text")
                .HasColumnName("eje");
            entity.Property(e => e.Esferico)
                .HasColumnType("text")
                .HasColumnName("esferico");
            entity.Property(e => e.IdLado)
                .HasColumnType("bit(1)")
                .HasColumnName("idLado");
            entity.Property(e => e.IdRegistro).HasColumnName("idRegistro");
            entity.Property(e => e.IdTipo)
                .HasColumnType("bit(1)")
                .HasColumnName("idTipo");

            entity.HasOne(d => d.IdRegistroNavigation).WithMany(p => p.Lente)
                .HasForeignKey(d => d.IdRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkIdLente_IdRegistro");
        });

        modelBuilder.Entity<Ojo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ojo");

            entity.HasIndex(e => e.IdRegistro, "fkIdOjo_IdRegistro_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasColumnType("text")
                .HasColumnName("ad");
            entity.Property(e => e.Adicion)
                .HasColumnType("text")
                .HasColumnName("adicion");
            entity.Property(e => e.Ap)
                .HasColumnType("text")
                .HasColumnName("ap");
            entity.Property(e => e.Cilindrico)
                .HasColumnType("text")
                .HasColumnName("cilindrico");
            entity.Property(e => e.Di)
                .HasColumnType("text")
                .HasColumnName("di");
            entity.Property(e => e.Eje)
                .HasColumnType("text")
                .HasColumnName("eje");
            entity.Property(e => e.Esferico)
                .HasColumnType("text")
                .HasColumnName("esferico");
            entity.Property(e => e.IdLado)
                .HasColumnType("bit(1)")
                .HasColumnName("idLado");
            entity.Property(e => e.IdRegistro).HasColumnName("idRegistro");

            entity.HasOne(d => d.IdRegistroNavigation).WithMany(p => p.Ojo)
                .HasForeignKey(d => d.IdRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkIdOjo_IdRegistro");
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("paciente");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cp)
                .HasColumnType("text")
                .HasColumnName("cp");
            entity.Property(e => e.Direccion)
                .HasColumnType("text")
                .HasColumnName("direccion");
            entity.Property(e => e.Edad).HasColumnName("edad");
            entity.Property(e => e.Eliminado)
                .HasColumnType("bit(1)")
                .HasColumnName("eliminado");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Nombre)
                .HasColumnType("text")
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasColumnType("text")
                .HasColumnName("telefono");
            entity.Property(e => e.Timestamp)
                .HasColumnType("datetime")
                .HasColumnName("timestamp");
        });

        modelBuilder.Entity<Registro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("registro");

            entity.HasIndex(e => e.IdPaciente, "fkRegistro_Paciente_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdPaciente).HasColumnName("idPaciente");
            entity.Property(e => e.Notas).HasColumnType("text");
            entity.Property(e => e.Observaciones).HasColumnType("text");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Registro)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkIdRegistro_IdPaciente");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
