using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionRestaurante.Configuraciones;

/// <summary>
/// Mapeo explícito de la entidad Pedido a la tabla Pedido. El estado se guarda como texto.
/// </summary>
public class PedidoConfiguracion : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> constructor)
    {
        constructor.ToTable("Pedido", tabla =>
            tabla.HasCheckConstraint("CK_Pedido_Total", "\"Total\" >= 0"));

        constructor.HasKey(pedido => pedido.IdPedido);

        constructor.Property(pedido => pedido.IdPedido)
            .HasColumnName("IdPedido")
            .ValueGeneratedOnAdd();

        constructor.Property(pedido => pedido.IdCliente)
            .HasColumnName("IdCliente");

        constructor.Property(pedido => pedido.IdMesa)
            .HasColumnName("IdMesa");

        constructor.Property(pedido => pedido.FechaPedido)
            .HasColumnName("FechaPedido")
            .IsRequired();

        constructor.Property(pedido => pedido.Estado)
            .HasColumnName("Estado")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(pedido => pedido.Total)
            .HasColumnName("Total")
            .IsRequired();

        constructor.Property(pedido => pedido.Observaciones)
            .HasColumnName("Observaciones")
            .HasMaxLength(500);

        constructor.Property(pedido => pedido.FechaModificacion)
            .HasColumnName("FechaModificacion");

        constructor.HasOne(pedido => pedido.Cliente)
            .WithMany(cliente => cliente.ListaPedido)
            .HasForeignKey(pedido => pedido.IdCliente)
            .HasConstraintName("FK_Pedido_Cliente")
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne(pedido => pedido.Mesa)
            .WithMany(mesa => mesa.ListaPedido)
            .HasForeignKey(pedido => pedido.IdMesa)
            .HasConstraintName("FK_Pedido_Mesa")
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasIndex(pedido => pedido.IdCliente)
            .HasDatabaseName("IX_Pedido_IdCliente");

        constructor.HasIndex(pedido => pedido.IdMesa)
            .HasDatabaseName("IX_Pedido_IdMesa");

        constructor.HasIndex(pedido => pedido.FechaPedido)
            .HasDatabaseName("IX_Pedido_FechaPedido");

        constructor.HasIndex(pedido => pedido.Estado)
            .HasDatabaseName("IX_Pedido_Estado");
    }
}
