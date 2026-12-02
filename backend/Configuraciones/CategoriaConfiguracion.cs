using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRestaurante.Configuraciones;

/// <summary>
/// Mapeo explícito de la entidad Categoria a la tabla Categoria.
/// </summary>
public class CategoriaConfiguracion : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> constructor)
    {
        constructor.ToTable("Categoria");

        constructor.HasKey(categoria => categoria.IdCategoria);

        constructor.Property(categoria => categoria.IdCategoria)
            .HasColumnName("IdCategoria")
            .ValueGeneratedOnAdd();

        constructor.Property(categoria => categoria.Nombre)
            .HasColumnName("Nombre")
            .HasMaxLength(100)
            .IsRequired();

        constructor.Property(categoria => categoria.Descripcion)
            .HasColumnName("Descripcion")
            .HasMaxLength(250);

        constructor.Property(categoria => categoria.EsActivo)
            .HasColumnName("EsActivo")
            .IsRequired();

        constructor.Property(categoria => categoria.FechaCreacion)
            .HasColumnName("FechaCreacion")
            .IsRequired();

        constructor.Property(categoria => categoria.FechaModificacion)
            .HasColumnName("FechaModificacion");

        constructor.HasIndex(categoria => categoria.Nombre)
            .HasDatabaseName("IX_Categoria_Nombre");
    }
}
