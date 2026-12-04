using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.VincularUsuario;

public class VincularUsuarioCommandHandler(
    IVeiculoRepository veiculoRepository,
    IUsuarioRepository usuarioRepository)
{
    public async Task<Resultado> Handle(VincularUsuarioCommand command, CancellationToken c)
    {
        var veiculo = await veiculoRepository.ObterPorIdComUsuariosAsync(command.VeiculoId, c);
        if (veiculo is null ||
            !veiculo.PodeSerGerenciadoPor(command.Solicitante.UsuarioId, command.Solicitante.EhAdministrador))
            return Resultado.Falha("Veículo não encontrado.");

        if (!command.Solicitante.EhAdministrador)
            return Resultado.Falha("Somente administradores podem vincular usuários. Solicite a um administrador.");
        var usuario = await usuarioRepository.ObterPorIdAsync(command.UsuarioIdAVincular, c);

        if (usuario is null || !usuario.Ativo)
            return Resultado.Falha("Só é possível vincular usuários ativos.");

        if (veiculo.UsuarioEstaVinculado(usuario.Id))
            return Resultado.Falha("O usuário já está vinculado a este veículo.");

        veiculo.AdicionarUsuario(usuario);
        await veiculoRepository.SalvarAlteracoesAsync(c);

        return Resultado.Ok();
    }
}