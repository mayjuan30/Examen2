using FoodCampus.Application.Interfaces;
using FoodCampus.Application.Services;
using FoodCampus.Domain.Entities;
using FoodCampus.Domain.Extensions;
using FoodCampus.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

// Paso 1: Configurar Inyección de Dependencias
var serviceProvider = new ServiceCollection()
    .AddSingleton<IRestauranteRepository, RestauranteRepository>()
    .AddSingleton<IPedidoRepository, PedidoRepository>()
    .AddSingleton<FoodCampusService>()
    .BuildServiceProvider();

// C# 14: Uso de genéricos no vinculados (Unbound generics) con nameof para auditoría o logging
// Esto permite obtener el nombre del tipo genérico sin especificar sus argumentos.
Console.WriteLine($"[INFO] Registrando servicios para el repositorio genérico: {nameof(IRestauranteRepository)}");

var foodCampusService = serviceProvider.GetRequiredService<FoodCampusService>();

// Paso 2: Menú Interactivo
bool salir = false;
while (!salir)
{
    Console.ResetColor();
    Console.WriteLine("\n--- FoodCampus - Sistema de Pedidos ---");
    Console.WriteLine("1. Ver Restaurantes Disponibles");
    Console.WriteLine("2. Registrar Nuevo Pedido");
    Console.WriteLine("3. Salir");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine(), out int opcion))
    {
        MostrarError("Opción no válida. Ingrese un número.");
        continue;
    }

    switch (opcion)
    {
        case 1:
            await ConsultarRestaurantes();
            break;
        case 2:
            await RegistrarPedido();
            break;
        case 3:
            salir = true;
            break;
        default:
            MostrarError("Opción fuera de rango.");
            break;
    }
}

async Task ConsultarRestaurantes()
{
    try
    {
        var restaurantes = await foodCampusService.ObtenerRestaurantesAsync();
        Console.WriteLine("\nLista de Restaurantes:");
        foreach (var r in restaurantes)
        {
            string estado = r.EstaAbierto ? "ABIERTO" : "CERRADO";
            Console.WriteLine($"- [{r.Id}] {r.Nombre} ({estado}) - Horario: {r.HorarioApertura} a {r.HorarioCierre}");
        }
    }
    catch (Exception ex)
    {
        MostrarError($"Error al consultar restaurantes: {ex.Message}");
    }
}

async Task RegistrarPedido()
{
    try
    {
        Console.Write("\nIngrese el ID del Restaurante: ");
        if (!Guid.TryParse(Console.ReadLine(), out Guid restauranteId))
        {
            MostrarError("ID de Restaurante inválido.");
            return;
        }

        var restaurante = await foodCampusService.ObtenerRestaurantePorIdAsync(restauranteId);
        if (restaurante == null)
        {
            MostrarError("El restaurante no existe.");
            return;
        }

        var pedido = new Pedido { RestauranteId = restauranteId };

        Console.Write("Ingrese el Costo de Envío: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal costo))
        {
            MostrarError("Monto inválido para el costo de envío.");
            return;
        }
        pedido.CostoEnvio = costo;

        Console.Write("¿Desea agregar un platillo? (s/n): ");
        while (Console.ReadLine()?.ToLower() == "s")
        {
            Console.Write("Nombre del Platillo: ");
            string nombre = Console.ReadLine() ?? "Sin Nombre";

            Console.Write("Precio Unitario: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
            {
                MostrarError("Precio inválido. Platillo no agregado.");
                continue;
            }

            Console.Write("Cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad))
            {
                MostrarError("Cantidad inválida. Platillo no agregado.");
                continue;
            }

            pedido.Detalles.Add(new DetallePedido 
            { 
                Platillo = nombre, 
                PrecioUnitario = precio, 
                Cantidad = cantidad 
            });

            Console.Write("¿Agregar otro platillo? (s/n): ");
        }

        await foodCampusService.RegistrarPedidoAsync(pedido);
        Console.WriteLine("¡Pedido registrado exitosamente!");
    }
    catch (ArgumentException ex)
    {
        MostrarError($"Error de validación: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        MostrarError($"Error de negocio: {ex.Message}");
    }
    catch (Exception ex)
    {
        MostrarError($"Error inesperado: {ex.Message}");
    }
}

void MostrarError(string mensaje)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[ERROR] {mensaje}");
    Console.ResetColor();
}
