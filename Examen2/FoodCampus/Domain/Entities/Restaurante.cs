namespace FoodCampus.Domain.Entities;

public class Restaurante
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public TimeOnly HorarioApertura { get; set; }
    public TimeOnly HorarioCierre { get; set; }
}
