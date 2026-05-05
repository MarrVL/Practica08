namespace PRACTICA08.Repository;
using PRACTICA08.Models;
using Microsoft.EntityFrameworkCore;    


public class OrderRepository : IOrderRepository
{
    // Nuestra conexión privada a la base de datos (el Contexto).
    private readonly Practica08Context _context;
    private IOrderRepository _orderRepositoryImplementation;

    // Constructor: Recibimos el contexto por inyección de dependencias.
    public OrderRepository(Practica08Context context, IOrderRepository orderRepositoryImplementation)
    {
        _context = context;
        _orderRepositoryImplementation = orderRepositoryImplementation;
    }

    // Método para obtener los detalles de una orden específica.
    public async Task<IEnumerable<OrderDetailDto>> GetOrderDetailsAsync(int orderId)
    {
        // 1. Empezamos en la tabla 'Orderdetails'.
        return await _context.Ordendetalles
            // 2. Filtramos: solo las filas que coincidan con el ID de la orden que nos pasaron.
            .Where(od => od.OrderId == orderId)
            // y la cantidad a nuestro objeto OrderDetailDto.
            .Select(od => new OrderDetailDto
            {
                ProductName = od.Product.Name,
                Quantity = od.Quantity
            })
            // 4. Ejecutamos la consulta de forma asíncrona y lo convertimos a una lista.
            .ToListAsync();
    }

    public Task<int> GetTotalProductsInOrderAsync(int orderId)
    {
        throw new NotImplementedException();
    }
}