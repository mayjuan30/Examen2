using FoodCampus.Domain.Entities;
using FoodCampus.Application.Interfaces;

namespace FoodCampus.Application.Services;

public class FoodCampusService(IRestauranteRepository restauranteRepository, IPedidoRepository pedidoRepository)
{
    private readonly IRestauranteRepository _restauranteRepository = restauranteRepository;
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;

    public async Task RegistrarPedidoAsync(Pedido pedido)
    {
        if (pedido.Detalles.Count == 0)
        {
            throw new InvalidOperationException("El pedido debe contener al menos un platillo.");
        }

        await _pedidoRepository.CreateAsync(pedido);
    }

    public Task<IEnumerable<Restaurante>> ObtenerRestaurantesAsync() => _restauranteRepository.GetAllAsync();
    
    public Task<Restaurante?> ObtenerRestaurantePorIdAsync(Guid id) => _restauranteRepository.GetByIdAsync(id);
}
