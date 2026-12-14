using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Notificacoes.Commands.MarcarNotificacaoComoLida;

public class MarcarNotificacaoComoLidaCommandHandler(INotificacaoRepository notificacaoRepository)
{
    public async Task<Resultado> Handle(MarcarNotificacaoComoLidaCommand command, CancellationToken c)
    {
        var notificacao = await notificacaoRepository.ObterPorIdAsync(command.NotificacaoId, c);

        // Mesma resposta para "não existe" e "é de outra pessoa".
        if (notificacao is null || notificacao.UsuarioId != command.UsuarioId)
            return Resultado.Falha("Notificação não encontrada.");

        notificacao.MarcarComoLida();
        await notificacaoRepository.SalvarAlteracoesAsync(c);

        return Resultado.Ok();
    }
}