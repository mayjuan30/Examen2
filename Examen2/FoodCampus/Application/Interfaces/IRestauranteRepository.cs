using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Interfaces;

public interface IRestauranteRepository
{
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<Restaurante?> GetByIdAsync(Guid id);
}
