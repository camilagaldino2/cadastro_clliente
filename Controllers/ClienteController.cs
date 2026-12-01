using Cadastro_cliente.Model;
using Cadastro_cliente.Services;
using Microsoft.AspNetCore.Mvc;
 
namespace Cadastro_cliente.Controllers;
 
[ApiController]
[Route("api/clientes")]
public class ClienteController : ControllerBase
{
    private readonly ClienteService _clienteService;
 
 
    public ClienteController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }
 
    [HttpGet]
    public async Task<ActionResult<List<Cliente>>> Listar()
    {
        List<Cliente> clientes =
            await _clienteService.ListarTodosAsync();
 
        return Ok(clientes);
    }
}