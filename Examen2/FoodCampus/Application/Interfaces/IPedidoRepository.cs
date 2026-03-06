using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Interfaces;

public interface IPedidoRepository
{
    Task CreateAsync(Pedido pedido);
}
