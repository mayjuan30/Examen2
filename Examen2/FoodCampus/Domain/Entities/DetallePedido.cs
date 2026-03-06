namespace FoodCampus.Domain.Entities;

public class DetallePedido
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Platillo { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }

    public int Cantidad
    {
        get => field;
        set
        {
            if (value < 1)
                throw new ArgumentException("La cantidad debe ser al menos 1.", nameof(Cantidad));
            field = value;
        }
    }
}
