using ClientesAPI.DTOs;

namespace ClientesAPI.Services;

public interface IClienteService
{
    Task<PagedResultDto<ClienteResumoDto>> ObterTodosAsync(
        int pagina, int tamanhoPagina, string? busca, bool? ativo);
    Task<ClienteResponseDto?> ObterPorIdAsync(int id);
    Task<ClienteResponseDto> CriarAsync(CriarClienteDto dto);
    Task<ClienteResponseDto?> AtualizarAsync(int id, AtualizarClienteDto dto);
    Task<bool> DeletarAsync(int id);
    Task<bool> AtivarDesativarAsync(int id, bool ativo);
}
