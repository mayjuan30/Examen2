namespace FoodCampus.Domain.Entities;

public class Pedido
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid RestauranteId { get; set; }
    public DateTime FechaPedido { get; set; } = DateTime.UtcNow;
    public List<DetallePedido> Detalles { get; set; } = [];

    public decimal CostoEnvio
    {
        get => field;
        set
        {
            if (value < 0)
                throw new ArgumentException("El costo de envío no puede ser negativo.", nameof(CostoEnvio));
            field = value;
        }
    }
}
