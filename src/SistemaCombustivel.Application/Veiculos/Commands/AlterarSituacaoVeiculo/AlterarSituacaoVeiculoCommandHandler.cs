using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.AlterarSituacaoVeiculo;

public class AlterarSituacaoVeiculoCommandHandler(IVeiculoRepository veiculoRepository)
{
    public async Task<Resultado> Handle(AlterarSituacaoVeiculoCommand command, CancellationToken c)
    {
        var veiculo = await veiculoRepository.ObterPorIdComUsuariosAsync(command.VeiculoId, c);
        if (veiculo is null ||
            !veiculo.PodeSerGerenciadoPor(command.Solicitante.UsuarioId, command.Solicitante.EhAdministrador))
            return Resultado.Falha("Veículo não encontrado.");

        if (veiculo.Ativo == command.Ativo)
            return Resultado.Falha(command.Ativo ? "O veículo já está ativo." : "O veículo já está inativo.");

        if (command.Ativo) veiculo.Reativar();
        else veiculo.Desativar();

        await veiculoRepository.SalvarAlteracoesAsync(c);
        return Resultado.Ok();
    }
}