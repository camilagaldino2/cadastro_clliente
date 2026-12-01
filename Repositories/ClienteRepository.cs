using Cadastro_cliente.Data;
using Cadastro_cliente.Model;
using Npgsql;
 
namespace Cadastro_cliente.Repositories;
 
public class ClienteRepository
{
    private readonly ConexaoBanco _conexaoBanco;
 
    public ClienteRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }
 
    public async Task<List<Cliente>> ListarTodosAsync()
    {
        List<Cliente> Clientes = new();
 
        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();
 
        string sql = """
            SELECT id_Cliente, nome, preco, quantidade_estoque
            FROM Cliente
            ORDER BY nome;
            """;
 
        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);
 
        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();
 
        int colunaIdCliente = leitor.GetOrdinal("id_Cliente");
        int colunaNome = leitor.GetOrdinal("nome");
        int colunaCpf = leitor.GetOrdinal("cpf");
        int colunaEmail = leitor.GetOrdinal("email");
        int colunaTelefone = leitor.GetOrdinal("telefone");
        int colunaDataNascimento = leitor.GetOrdinal("datanascimento");
        int colunaAtiva = leitor.GetOrdinal("ativa");
 
        while (await leitor.ReadAsync())
        {
            Cliente Cliente = new Cliente(
                leitor.GetInt32(colunaIdCliente),
                leitor.GetString(colunaNome),
                leitor.GetString(colunaCpf),
                leitor.GetString(colunaEmail),
                leitor.GetString(colunaTelefone),
                leitor.GetString(colunaDataNascimento),
                leitor.GetBoolean(colunaAtiva)
            );
 
            Clientes.Add(Cliente);
        }
 
        return Clientes;
    }
}
 