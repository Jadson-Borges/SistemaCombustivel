using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.DesvincularUsuario;

public class DesvincularUsuarioCommandHandler(IVeiculoRepository veiculoRepository)
{
    public async Task<Resultado> Handle(DesvincularUsuarioCommand command, CancellationToken c)
    {
        var veiculo = await veiculoRepository.ObterPorIdComUsuariosAsync(command.VeiculoId, c);
        if (veiculo is null ||
            !veiculo.PodeSerGerenciadoPor(command.Solicitante.UsuarioId, command.Solicitante.EhAdministrador))
            return Resultado.Falha("Veículo não encontrado.");

        if (!command.Solicitante.EhAdministrador)
            return Resultado.Falha("Somente administradores podem desvincular usuários. Solicite a um administrador.");

        var vinculo = veiculo.ObterVinculo(command.UsuarioIdADesvincular);
        if (vinculo is null)
            return Resultado.Falha("O usuário não está vinculado a este veículo.");

        if (veiculo.Usuarios.Count <= 1)
            return Resultado.Falha(
                "O veículo precisa manter pelo menos um usuário vinculado. Vincule outro usuário antes de desvincular este.");

        veiculoRepository.RemoverVinculo(vinculo);                // marca a linha para exclusão no banco
        veiculo.RemoverUsuario(command.UsuarioIdADesvincular);    // deixa o objeto em memória coerente

        await veiculoRepository.SalvarAlteracoesAsync(c);
        return Resultado.Ok();
    }
}