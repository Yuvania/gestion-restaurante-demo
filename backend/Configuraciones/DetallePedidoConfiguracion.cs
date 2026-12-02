using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRestaurante.Configuraciones;

/// <summary>
/// Mapeo explícito de la entidad DetallePedido a la tabla DetallePedido.
/// </summary>
public class DetallePedidoConfiguracion : IEntityTypeConfiguration<DetallePedido>
{
    public void Configure(EntityTypeBuilder<DetallePedido> constructor)
    {
        constructor.ToTable("DetallePedido", tabla =>
        {
            tabla.HasCheckConstraint("CK_DetallePedido_Cantidad", "\"Cantidad\" > 0");
            tabla.HasCheckConstraint("CK_DetallePedido_PrecioUnitario", "\"PrecioUnitario\" > 0");
        });

        constructor.HasKey(detalle => detalle.IdDetallePedido);

        constructor.Property(detalle => detalle.IdDetallePedido)
            .HasColumnName("IdDetallePedido")
            .ValueGeneratedOnAdd();

        constructor.Property(detalle => detalle.IdPedido)
            .HasColumnName("IdPedido")
            .IsRequired();

        constructor.Property(detalle => detalle.IdProducto)
            .HasColumnName("IdProducto")
            .IsRequired();

        constructor.Property(detalle => detalle.Cantidad)
            .HasColumnName("Cantidad")
            .IsRequired();

        constructor.Property(detalle => detalle.PrecioUnitario)
            .HasColumnName("PrecioUnitario")
            .IsRequired();

        constructor.Property(detalle => detalle.Subtotal)
            .HasColumnName("Subtotal")
            .IsRequired();

        constructor.Property(detalle => detalle.Observaciones)
            .HasColumnName("Observaciones")
            .HasMaxLength(250);

        constructor.HasOne(detalle => detalle.Pedido)
            .WithMany(pedido => pedido.ListaDetallePedido)
            .HasForeignKey(detalle => detalle.IdPedido)
            .HasConstraintName("FK_DetallePedido_Pedido")
            .OnDelete(DeleteBehavior.Cascade);

        constructor.HasOne(detalle => detalle.Producto)
            .WithMany(producto => producto.ListaDetallePedido)
            .HasForeignKey(detalle => detalle.IdProducto)
            .HasConstraintName("FK_DetallePedido_Producto")
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasIndex(detalle => detalle.IdPedido)
            .HasDatabaseName("IX_DetallePedido_IdPedido");

        constructor.HasIndex(detalle => detalle.IdProducto)
            .HasDatabaseName("IX_DetallePedido_IdProducto");
    }
}
