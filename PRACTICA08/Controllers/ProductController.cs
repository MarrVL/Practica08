using Microsoft.AspNetCore.Mvc;

namespace PRACTICA08.Controllers;
using PRACTICA08.Models;
using PRACTICA08.Repository;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    // Creamos un espacio para guardar el repositorio, pero usamos la interfaz para no ser "rígidos".
    private readonly IProductRepository _productRepository;

    // El constructor: aquí es donde la Magia de la Inyección de Dependencias nos pasa el repositorio.
    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <summary>
    /// Ejercicio 2: Obtener los Productos con Precio Mayor a un Valor Específico
    /// </summary>
    /// <param name="minPrice">Precio mínimo para filtrar los productos</param>
    /// <returns>Lista de productos con precio mayor al especificado</returns>
    
    // Este método responde a una petición GET.
    [HttpGet]
    public async Task<IActionResult> GetProductsByPrice([FromQuery] decimal minPrice)
    {
        // Le pedimos al repositorio que haga la chamba de buscar en la base de datos.
        // Usamos 'await' porque el método del repositorio es asíncrono.
        var products = await _productRepository.GetProductsByPriceAsync(minPrice);
        return Ok(products);
    }
}