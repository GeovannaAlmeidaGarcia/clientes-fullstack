using ClientesAPI.Data;
using ClientesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientesAPI.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Cliente> clientes, int total)> ObterTodosAsync(
        int pagina, int tamanhoPagina, string? busca, bool? ativo)
    {
        var query = _context.Clientes
            .Include(c => c.Endereco)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.ToLower();
            query = query.Where(c =>
                c.Nome.ToLower().Contains(busca) ||
                c.Email.ToLower().Contains(busca) ||
                c.CPF.Contains(busca));
        }

        if (ativo.HasValue)
            query = query.Where(c => c.Ativo == ativo.Value);

        var total = await query.CountAsync();

        var clientes = await query
            .OrderBy(c => c.Nome)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        return (clientes, total);
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
        => await _context.Clientes
            .Include(c => c.Endereco)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Cliente?> ObterPorEmailAsync(string email)
        => await _context.Clientes
            .Include(c => c.Endereco)
            .FirstOrDefaultAsync(c => c.Email == email);

    public async Task<Cliente?> ObterPorCPFAsync(string cpf)
        => await _context.Clientes
            .Include(c => c.Endereco)
            .FirstOrDefaultAsync(c => c.CPF == cpf);

    public async Task<Cliente> CriarAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<Cliente> AtualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<bool> DeletarAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null) return false;

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExisteEmailAsync(string email, int? ignorarId = null)
    {
        var query = _context.Clientes.Where(c => c.Email == email);
        if (ignorarId.HasValue)
            query = query.Where(c => c.Id != ignorarId.Value);
        return await query.AnyAsync();
    }

    public async Task<bool> ExisteCPFAsync(string cpf, int? ignorarId = null)
    {
        var query = _context.Clientes.Where(c => c.CPF == cpf);
        if (ignorarId.HasValue)
            query = query.Where(c => c.Id != ignorarId.Value);
        return await query.AnyAsync();
    }

    public async Task<int> SalvarAlteracoesAsync()
        => await _context.SaveChangesAsync();
}
