using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRestaurante.Configuraciones;

/// <summary>
/// Mapeo explícito de la entidad Mesa a la tabla Mesa. El estado se guarda como texto.
/// </summary>
public class MesaConfiguracion : IEntityTypeConfiguration<Mesa>
{
    public void Configure(EntityTypeBuilder<Mesa> constructor)
    {
        constructor.ToTable("Mesa", tabla =>
            tabla.HasCheckConstraint("CK_Mesa_Capacidad", "\"Capacidad\" > 0"));

        constructor.HasKey(mesa => mesa.IdMesa);

        constructor.Property(mesa => mesa.IdMesa)
            .HasColumnName("IdMesa")
            .ValueGeneratedOnAdd();

        constructor.Property(mesa => mesa.NumeroMesa)
            .HasColumnName("NumeroMesa")
            .IsRequired();

        constructor.Property(mesa => mesa.Capacidad)
            .HasColumnName("Capacidad")
            .IsRequired();

        constructor.Property(mesa => mesa.Estado)
            .HasColumnName("Estado")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(mesa => mesa.EsActivo)
            .HasColumnName("EsActivo")
            .IsRequired();

        constructor.Property(mesa => mesa.FechaCreacion)
            .HasColumnName("FechaCreacion")
            .IsRequired();

        constructor.HasIndex(mesa => mesa.NumeroMesa)
            .IsUnique()
            .HasDatabaseName("IX_Mesa_NumeroMesa");
    }
}
