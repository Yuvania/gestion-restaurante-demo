using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRestaurante.Configuraciones;

/// <summary>
/// Mapeo explícito de la entidad Cliente a la tabla Cliente.
/// </summary>
public class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> constructor)
    {
        constructor.ToTable("Cliente");

        constructor.HasKey(cliente => cliente.IdCliente);

        constructor.Property(cliente => cliente.IdCliente)
            .HasColumnName("IdCliente")
            .ValueGeneratedOnAdd();

        constructor.Property(cliente => cliente.Nombre)
            .HasColumnName("Nombre")
            .HasMaxLength(100)
            .IsRequired();

        constructor.Property(cliente => cliente.PrimerApellido)
            .HasColumnName("PrimerApellido")
            .HasMaxLength(100);

        constructor.Property(cliente => cliente.SegundoApellido)
            .HasColumnName("SegundoApellido")
            .HasMaxLength(100);

        constructor.Property(cliente => cliente.Telefono)
            .HasColumnName("Telefono")
            .HasMaxLength(20);

        constructor.Property(cliente => cliente.CorreoElectronico)
            .HasColumnName("CorreoElectronico")
            .HasMaxLength(150);

        constructor.Property(cliente => cliente.EsActivo)
            .HasColumnName("EsActivo")
            .IsRequired();

        constructor.Property(cliente => cliente.FechaCreacion)
            .HasColumnName("FechaCreacion")
            .IsRequired();

        constructor.Property(cliente => cliente.FechaModificacion)
            .HasColumnName("FechaModificacion");

        constructor.HasIndex(cliente => cliente.Nombre)
            .HasDatabaseName("IX_Cliente_Nombre");

        constructor.HasIndex(cliente => cliente.Telefono)
            .HasDatabaseName("IX_Cliente_Telefono");
    }
}
