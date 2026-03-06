using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Infrastructure.Repositories;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly List<Restaurante> _restaurantes = 
    [
        new Restaurante { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Nombre = "Bocadillos Campus", Direccion = "Calle 1, Campus", HorarioApertura = new TimeOnly(8, 0), HorarioCierre = new TimeOnly(18, 0) },
        new Restaurante { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Nombre = "Sabor Estudiantil", Direccion = "Avenida 5, Campus", HorarioApertura = new TimeOnly(10, 0), HorarioCierre = new TimeOnly(22, 0) }
    ];

    public async Task<IEnumerable<Restaurante>> GetAllAsync() => await Task.FromResult(_restaurantes);

    public async Task<Restaurante?> GetByIdAsync(Guid id) => await Task.FromResult(_restaurantes.FirstOrDefault(r => r.Id == id));
}
