using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Queries.ListarVinculosVeiculo;

public class ListarVinculosVeiculoQueryHandler(
    IVeiculoRepository veiculoRepository,
    IUsuarioRepository usuarioRepository)
{
    public async Task<Resultado<VinculosVeiculoDto>> Handle(ListarVinculosVeiculoQuery query, CancellationToken c)
    {
        var veiculo = await veiculoRepository.ObterPorIdComUsuariosAsync(query.VeiculoId, c);

        // Mesma resposta para "não existe" e "sem permissão".
        if (veiculo is null ||
            !veiculo.PodeSerGerenciadoPor(query.Solicitante.UsuarioId, query.Solicitante.EhAdministrador))
            return Resultado<VinculosVeiculoDto>.Falha("Veículo não encontrado.");

        var vinculos = veiculo.Usuarios
            .OrderBy(uv => uv.Usuario.NomeUsuario)
            .Select(uv => new VinculoDto(
                uv.Usuario.Id, uv.Usuario.NomeUsuario, uv.Usuario.Email, uv.Usuario.Ativo, uv.DataVinculo))
            .ToList();

        // Só o administrador vincula, então só ele recebe a lista de usuários que podem ser escolhidos
        // (ativos e ainda não vinculados).
        var disponiveis = new List<UsuarioOpcaoDto>();
        if (query.Solicitante.EhAdministrador)
        {
            var jaVinculados = vinculos.Select(v => v.UsuarioId).ToHashSet();
            var usuarios = await usuarioRepository.ListarAsync(c);
            disponiveis = usuarios
                .Where(u => u.Ativo && !jaVinculados.Contains(u.Id))
                .OrderBy(u => u.NomeUsuario)
                .Select(u => new UsuarioOpcaoDto(u.Id, u.NomeUsuario, u.Email))
                .ToList();
        }

        return Resultado<VinculosVeiculoDto>.Ok(
            new VinculosVeiculoDto(vinculos, disponiveis, !veiculo.TemUsuarioAtivoVinculado()));
    }
}