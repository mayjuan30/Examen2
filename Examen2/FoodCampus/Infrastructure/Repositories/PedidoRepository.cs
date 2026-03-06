using System.Data;
using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace FoodCampus.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString = "workstation id=develop-utm2u.mssql.somee.com;packet size=4096;user id=jmayito_SQLLogin_1;pwd=gxz8yw59at;data source=develop-utm2u.mssql.somee.com;persist security info=False;initial catalog=develop-utm2u;TrustServerCertificate=True;";

    public async Task CreateAsync(Pedido pedido)
    {
        using IDbConnection db = new SqlConnection(_connectionString);
        db.Open();
        using var transaction = db.BeginTransaction();

        try
        {
            // Insertar Maestro (Pedido) y obtener el ID generado si se desea usar OUTPUT INSERTED.IdPedido
            // En este caso, usamos el Id que ya trae la entidad (Guid)
            const string sqlPedido = @"
                INSERT INTO Pedido (Id, RestauranteId, FechaPedido, CostoEnvio)
                OUTPUT INSERTED.Id
                VALUES (@Id, @RestauranteId, @FechaPedido, @CostoEnvio)";

            var idPedido = await db.ExecuteScalarAsync<Guid>(sqlPedido, new 
            { 
                pedido.Id, 
                pedido.RestauranteId, 
                pedido.FechaPedido, 
                pedido.CostoEnvio 
            }, transaction);

            // Insertar Detalles (DetallePedido)
            const string sqlDetalle = @"
                INSERT INTO DetallePedido (Id, PedidoId, Platillo, PrecioUnitario, Cantidad)
                VALUES (@Id, @PedidoId, @Platillo, @PrecioUnitario, @Cantidad)";

            foreach (var detalle in pedido.Detalles)
            {
                await db.ExecuteAsync(sqlDetalle, new 
                { 
                    detalle.Id, 
                    PedidoId = idPedido, 
                    detalle.Platillo, 
                    detalle.PrecioUnitario, 
                    detalle.Cantidad 
                }, transaction);
            }

            transaction.Commit();
        }
        catch (Exception)
        {
            transaction.Rollback();
            throw;
        }
    }
}
