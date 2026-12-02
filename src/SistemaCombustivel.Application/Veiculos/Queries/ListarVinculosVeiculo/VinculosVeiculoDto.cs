namespace SistemaCombustivel.Application.Veiculos.Queries.ListarVinculosVeiculo;

public record VinculoDto(int UsuarioId, string NomeUsuario, string Email, bool Ativo, DateTime DataVinculo);

public record UsuarioOpcaoDto(int Id, string NomeUsuario, string Email);

public record VinculosVeiculoDto(
    IReadOnlyList<VinculoDto> Vinculos,
    IReadOnlyList<UsuarioOpcaoDto> UsuariosDisponiveis,
    bool SemUsuarioAtivoVinculado);