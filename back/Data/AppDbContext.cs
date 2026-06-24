using ClientesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientesAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração de Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.CPF)
                .IsRequired()
                .HasMaxLength(14); // formato 000.000.000-00

            entity.HasIndex(e => e.CPF)
                .IsUnique();

            entity.Property(e => e.Telefone)
                .HasMaxLength(20);

            entity.Property(e => e.CriadoEm)
                .HasDefaultValueSql("GETUTCDATE()");

            // Relacionamento 1:1 com Endereço
            entity.HasOne(e => e.Endereco)
                .WithOne(e => e.Cliente)
                .HasForeignKey<Endereco>(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuração de Endereço
        modelBuilder.Entity<Endereco>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Logradouro)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Numero)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(e => e.Complemento)
                .HasMaxLength(100);

            entity.Property(e => e.Bairro)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Cidade)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Estado)
                .IsRequired()
                .HasMaxLength(2);

            entity.Property(e => e.CEP)
                .IsRequired()
                .HasMaxLength(9); // formato 00000-000
        });
    }
}
