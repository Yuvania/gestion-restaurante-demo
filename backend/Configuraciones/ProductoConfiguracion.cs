using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRestaurante.Configuraciones;

/// <summary>
/// Mapeo explícito de la entidad Producto a la tabla Producto.
/// </summary>
public class ProductoConfiguracion : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> constructor)
    {
        constructor.ToTable("Producto", tabla =>
            tabla.HasCheckConstraint("CK_Producto_Precio", "\"Precio\" > 0"));

        constructor.HasKey(producto => producto.IdProducto);

        constructor.Property(producto => producto.IdProducto)
            .HasColumnName("IdProducto")
            .ValueGeneratedOnAdd();

        constructor.Property(producto => producto.IdCategoria)
            .HasColumnName("IdCategoria")
            .IsRequired();

        constructor.Property(producto => producto.Nombre)
            .HasColumnName("Nombre")
            .HasMaxLength(100)
            .IsRequired();

        constructor.Property(producto => producto.Descripcion)
            .HasColumnName("Descripcion")
            .HasMaxLength(250);

        constructor.Property(producto => producto.Precio)
            .HasColumnName("Precio")
            .IsRequired();

        constructor.Property(producto => producto.EsActivo)
            .HasColumnName("EsActivo")
            .IsRequired();

        constructor.Property(producto => producto.FechaCreacion)
            .HasColumnName("FechaCreacion")
            .IsRequired();

        constructor.Property(producto => producto.FechaModificacion)
            .HasColumnName("FechaModificacion");

        constructor.HasOne(producto => producto.Categoria)
            .WithMany(categoria => categoria.ListaProducto)
            .HasForeignKey(producto => producto.IdCategoria)
            .HasConstraintName("FK_Producto_Categoria")
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasIndex(producto => producto.Nombre)
            .HasDatabaseName("IX_Producto_Nombre");

        constructor.HasIndex(producto => producto.IdCategoria)
            .HasDatabaseName("IX_Producto_IdCategoria");
    }
}
