using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Nuevo estado del pedido: Pendiente, EnPreparacion, Completado o Cancelado.
/// </summary>
public class CambiarEstadoPedidoSolicitud
{
    [Required(ErrorMessage = "El estado del pedido es obligatorio (EnPreparacion, Completado o Cancelado).")]
    public EstadoPedido? Estado { get; set; }
}
