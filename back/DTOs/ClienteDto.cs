namespace ClientesAPI.DTOs;

// DTO para criação de endereço
public record EnderecoDto(
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Estado,
    string CEP
);

// DTO para criação de cliente
public record CriarClienteDto(
    string Nome,
    string Email,
    string CPF,
    string Telefone,
    DateTime DataNascimento,
    EnderecoDto? Endereco
);

// DTO para atualização de cliente
public record AtualizarClienteDto(
    string Nome,
    string Email,
    string Telefone,
    DateTime DataNascimento,
    EnderecoDto? Endereco
);

// DTO de resposta completa
public record ClienteResponseDto(
    int Id,
    string Nome,
    string Email,
    string CPF,
    string Telefone,
    DateTime DataNascimento,
    bool Ativo,
    DateTime CriadoEm,
    DateTime? AtualizadoEm,
    EnderecoResponseDto? Endereco
);

// DTO de resposta de endereço
public record EnderecoResponseDto(
    int Id,
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Estado,
    string CEP
);

// DTO de resposta resumida (para listagens)
public record ClienteResumoDto(
    int Id,
    string Nome,
    string Email,
    string CPF,
    string Telefone,
    bool Ativo
);

// DTO para paginação
public record PagedResultDto<T>(
    IEnumerable<T> Dados,
    int Total,
    int Pagina,
    int TamanhoPagina,
    int TotalPaginas
);
