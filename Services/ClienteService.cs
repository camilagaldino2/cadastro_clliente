using Cadastro_cliente.Model;
using Cadastro_cliente.Repositories;
 
namespace Cadastro_cliente.Services;
 
public class ClienteService
{
    private readonly ClienteRepository _ClienteRepository;
 
    public ClienteService(ClienteRepository ClienteRepository)
    {
        _ClienteRepository = ClienteRepository;
    }
 
    public async Task<List<Cliente>> ListarTodosAsync()
    {
        return await _ClienteRepository.ListarTodosAsync();
    }
}