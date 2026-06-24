using ClientesAPI.Models;

namespace ClientesAPI.Repositories;

public interface IClienteRepository
{
    Task<(IEnumerable<Cliente> clientes, int total)> ObterTodosAsync(
        int pagina, int tamanhoPagina, string? busca, bool? ativo);
    Task<Cliente?> ObterPorIdAsync(int id);
    Task<Cliente?> ObterPorEmailAsync(string email);
    Task<Cliente?> ObterPorCPFAsync(string cpf);
    Task<Cliente> CriarAsync(Cliente cliente);
    Task<Cliente> AtualizarAsync(Cliente cliente);
    Task<bool> DeletarAsync(int id);
    Task<bool> ExisteEmailAsync(string email, int? ignorarId = null);
    Task<bool> ExisteCPFAsync(string cpf, int? ignorarId = null);
    Task<int> SalvarAlteracoesAsync();
}
