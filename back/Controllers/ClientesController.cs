using ClientesAPI.DTOs;
using ClientesAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    /// <summary>Lista todos os clientes com paginação e filtros.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<ClienteResumoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10,
        [FromQuery] string? busca = null,
        [FromQuery] bool? ativo = null)
    {
        if (pagina < 1) pagina = 1;
        if (tamanhoPagina < 1 || tamanhoPagina > 100) tamanhoPagina = 10;

        var resultado = await _service.ObterTodosAsync(pagina, tamanhoPagina, busca, ativo);
        return Ok(resultado);
    }

    /// <summary>Obtém um cliente pelo ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var cliente = await _service.ObterPorIdAsync(id);
        return cliente is null ? NotFound(new { mensagem = $"Cliente {id} não encontrado." }) : Ok(cliente);
    }

    /// <summary>Cria um novo cliente.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarClienteDto dto)
    {
        try
        {
            var criado = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    /// <summary>Atualiza um cliente existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarClienteDto dto)
    {
        try
        {
            var atualizado = await _service.AtualizarAsync(id, dto);
            return atualizado is null
                ? NotFound(new { mensagem = $"Cliente {id} não encontrado." })
                : Ok(atualizado);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    /// <summary>Remove um cliente permanentemente.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deletar(int id)
    {
        var deletado = await _service.DeletarAsync(id);
        return deletado ? NoContent() : NotFound(new { mensagem = $"Cliente {id} não encontrado." });
    }

    /// <summary>Ativa ou desativa um cliente (soft delete).</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtivarDesativar(int id, [FromQuery] bool ativo)
    {
        var ok = await _service.AtivarDesativarAsync(id, ativo);
        return ok ? NoContent() : NotFound(new { mensagem = $"Cliente {id} não encontrado." });
    }
}
