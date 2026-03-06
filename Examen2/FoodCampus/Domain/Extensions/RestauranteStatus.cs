using FoodCampus.Domain.Entities;

namespace FoodCampus.Domain.Extensions;

public static class RestauranteStatus
{
    extension (Restaurante r)
    {
        public bool EstaAbierto
        {
            get
            {
                var ahora = TimeOnly.FromDateTime(DateTime.Now);
                return ahora >= r.HorarioApertura && ahora <= r.HorarioCierre;
            }
        }
    }
}
