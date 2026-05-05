using PRACTICA08.Models;

namespace PRACTICA08.Repository;

public interface IClientRepository {
    Task<IEnumerable<Cliente>> GetClientsByNameAsync(string name);
}