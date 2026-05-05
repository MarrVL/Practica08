namespace PRACTICA08.Controllers;
using Microsoft.AspNetCore.Mvc;
using Repository;


[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;

    public OrderController(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    /// <summary>
    /// Ejercicio 3: Obtener el Detalle de los Productos en una Orden
    /// </summary>
    /// <param name="orderId">ID de la orden</param>
    /// <returns>Lista de detalles de productos en la orden</returns>
    [HttpGet("{orderId}/products")]
    public async Task<IActionResult> GetOrderDetails(int orderId)
    {
        var details = await _orderRepository.GetOrderDetailsAsync(orderId);
        return Ok(details);
    }
}