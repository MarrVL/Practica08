using Microsoft.AspNetCore.Mvc;
using PRACTICA08.Repository;
using PRACTICA08.Models;
namespace PRACTICA08.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientBusquedaController : ControllerBase
{
    private readonly IClientRepository _clientRepository;
    private readonly Practica08Context _context;


    public ClientBusquedaController(IClientRepository clientRepository) => _clientRepository = clientRepository;
    
    [HttpGet]
    public async Task<ActionResult> GetClientsByName([FromQuery] string name) {
        var clients = await _clientRepository.GetClientsByNameAsync(name); 
        return Ok(clients); 
    }
}