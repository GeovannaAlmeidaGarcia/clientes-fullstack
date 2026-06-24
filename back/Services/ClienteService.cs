using ClientesAPI.DTOs;
using ClientesAPI.Models;
using ClientesAPI.Repositories;

namespace ClientesAPI.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResultDto<ClienteResumoDto>> ObterTodosAsync(
        int pagina, int tamanhoPagina, string? busca, bool? ativo)
    {
        var (clientes, total) = await _repository.ObterTodosAsync(pagina, tamanhoPagina, busca, ativo);

        var dados = clientes.Select(c => new ClienteResumoDto(
            c.Id, c.Nome, c.Email, c.CPF, c.Telefone, c.Ativo));

        var totalPaginas = (int)Math.Ceiling((double)total / tamanhoPagina);

        return new PagedResultDto<ClienteResumoDto>(dados, total, pagina, tamanhoPagina, totalPaginas);
    }

    public async Task<ClienteResponseDto?> ObterPorIdAsync(int id)
    {
        var cliente = await _repository.ObterPorIdAsync(id);
        return cliente is null ? null : MapearParaResponseDto(cliente);
    }

    public async Task<ClienteResponseDto> CriarAsync(CriarClienteDto dto)
    {
        if (await _repository.ExisteEmailAsync(dto.Email))
            throw new InvalidOperationException($"Já existe um cliente com o email '{dto.Email}'.");

        if (await _repository.ExisteCPFAsync(dto.CPF))
            throw new InvalidOperationException($"Já existe um cliente com o CPF '{dto.CPF}'.");

        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email,
            CPF = dto.CPF,
            Telefone = dto.Telefone,
            DataNascimento = dto.DataNascimento,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        if (dto.Endereco is not null)
        {
            cliente.Endereco = new Endereco
            {
                Logradouro = dto.Endereco.Logradouro,
                Numero = dto.Endereco.Numero,
                Complemento = dto.Endereco.Complemento,
                Bairro = dto.Endereco.Bairro,
                Cidade = dto.Endereco.Cidade,
                Estado = dto.Endereco.Estado,
                CEP = dto.Endereco.CEP
            };
        }

        var criado = await _repository.CriarAsync(cliente);
        return MapearParaResponseDto(criado);
    }

    public async Task<ClienteResponseDto?> AtualizarAsync(int id, AtualizarClienteDto dto)
    {
        var cliente = await _repository.ObterPorIdAsync(id);
        if (cliente is null) return null;

        if (await _repository.ExisteEmailAsync(dto.Email, id))
            throw new InvalidOperationException($"Já existe outro cliente com o email '{dto.Email}'.");

        cliente.Nome = dto.Nome;
        cliente.Email = dto.Email;
        cliente.Telefone = dto.Telefone;
        cliente.DataNascimento = dto.DataNascimento;
        cliente.AtualizadoEm = DateTime.UtcNow;

        if (dto.Endereco is not null)
        {
            if (cliente.Endereco is null)
            {
                cliente.Endereco = new Endereco { ClienteId = cliente.Id };
            }

            cliente.Endereco.Logradouro = dto.Endereco.Logradouro;
            cliente.Endereco.Numero = dto.Endereco.Numero;
            cliente.Endereco.Complemento = dto.Endereco.Complemento;
            cliente.Endereco.Bairro = dto.Endereco.Bairro;
            cliente.Endereco.Cidade = dto.Endereco.Cidade;
            cliente.Endereco.Estado = dto.Endereco.Estado;
            cliente.Endereco.CEP = dto.Endereco.CEP;
        }

        var atualizado = await _repository.AtualizarAsync(cliente);
        return MapearParaResponseDto(atualizado);
    }

    public async Task<bool> DeletarAsync(int id)
        => await _repository.DeletarAsync(id);

    public async Task<bool> AtivarDesativarAsync(int id, bool ativo)
    {
        var cliente = await _repository.ObterPorIdAsync(id);
        if (cliente is null) return false;

        cliente.Ativo = ativo;
        cliente.AtualizadoEm = DateTime.UtcNow;
        await _repository.AtualizarAsync(cliente);
        return true;
    }

    // ── Mapeamento ──────────────────────────────────────────────────────────

    private static ClienteResponseDto MapearParaResponseDto(Cliente c) => new(
        c.Id, c.Nome, c.Email, c.CPF, c.Telefone, c.DataNascimento,
        c.Ativo, c.CriadoEm, c.AtualizadoEm,
        c.Endereco is null ? null : new EnderecoResponseDto(
            c.Endereco.Id, c.Endereco.Logradouro, c.Endereco.Numero,
            c.Endereco.Complemento, c.Endereco.Bairro, c.Endereco.Cidade,
            c.Endereco.Estado, c.Endereco.CEP)
    );
}
