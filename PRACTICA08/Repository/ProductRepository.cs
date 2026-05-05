namespace PRACTICA08.Repository;
using PRACTICA08.Models;
using PRACTICA08.Repository;
using Microsoft.EntityFrameworkCore;


public class ProductRepository : IProductRepository
{
    private readonly Models.Practica08Context _context;

    public ProductRepository(Practica08Context context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Models.Producto>> GetProductsByPriceAsync(decimal minPrice)
    {
        return await _context.Productos
            .Where(p => p.Price > minPrice)
            .ToListAsync();
    }
}