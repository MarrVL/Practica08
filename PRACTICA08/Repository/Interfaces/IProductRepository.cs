namespace PRACTICA08.Repository;
using PRACTICA08.Models;

public interface IProductRepository
{
    Task<IEnumerable<Producto>> GetProductsByPriceAsync(decimal minPrice);
}