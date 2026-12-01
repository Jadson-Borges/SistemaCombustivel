using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Queries.ObterVeiculo;

public class ObterVeiculoQueryHandler(IVeiculoRepository veiculoRepository)
{
    public async Task<Resultado<VeiculoDetalheDto>> Handle(ObterVeiculoQuery query, CancellationToken c)
    {
        var veiculo = await veiculoRepository.ObterPorIdComUsuariosAsync(query.VeiculoId, c);

        // Mesma resposta para "não existe" e "sem permissão": não revela quais ids existem.
        if (veiculo is null ||
            !veiculo.PodeSerGerenciadoPor(query.Solicitante.UsuarioId, query.Solicitante.EhAdministrador))
            return Resultado<VeiculoDetalheDto>.Falha("Veículo não encontrado.");

        return Resultado<VeiculoDetalheDto>.Ok(new VeiculoDetalheDto(
            veiculo.Id, veiculo.Descricao, veiculo.Marca, veiculo.Modelo, veiculo.Placa,
            veiculo.KmInicial, veiculo.KmOficial, veiculo.Ativo));
    }
}