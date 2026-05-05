namespace PRACTICA08.Repository;
using PRACTICA08.Models;

public interface IOrderRepository
{
    // Método 1: Para traer una lista de detalles de una orden.
    // Usamos Task porque es asíncrono y IEnumerable porque devolveremos una colección.
    Task<IEnumerable<OrderDetailDto>> GetOrderDetailsAsync(int orderId);

    // Método 2: Para contar cuántos productos hay en total en una orden específica.
    Task<int> GetTotalProductsInOrderAsync(int orderId);
}

// Así no exponemos toda la base de datos si solo ocupamos el nombre y la cantidad.
public class OrderDetailDto
{
    public string ProductName { get; set; } = string.Empty;

    // Propiedad para la cantidad de productos comprados.
    public int Quantity { get; set; }
}