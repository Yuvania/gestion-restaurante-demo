using GestionRestaurante.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Datos;

/// <summary>
/// Contexto de Entity Framework Core sobre la base SQLite restaurante.db.
/// Los nombres de tablas y columnas se configuran en la carpeta Configuraciones.
/// </summary>
public class ContextoRestaurante : DbContext
{
    public ContextoRestaurante(DbContextOptions<ContextoRestaurante> opciones)
        : base(opciones)
    {
    }

    public DbSet<Categoria> Categoria => Set<Categoria>();

    public DbSet<Producto> Producto => Set<Producto>();

    public DbSet<Cliente> Cliente => Set<Cliente>();

    public DbSet<Mesa> Mesa => Set<Mesa>();

    public DbSet<Pedido> Pedido => Set<Pedido>();

    public DbSet<DetallePedido> DetallePedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder constructorModelo)
    {
        base.OnModelCreating(constructorModelo);
        constructorModelo.ApplyConfigurationsFromAssembly(typeof(ContextoRestaurante).Assembly);
    }
}
