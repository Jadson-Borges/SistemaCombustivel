using SistemaCombustivel.Application.Abstractions;

namespace SistemaCombustivel.Application.Notificacoes.Queries.ContarNotificacoesNaoLidas;

public class ContarNotificacoesNaoLidasQueryHandler(INotificacaoRepository notificacaoRepository)
{
    public async Task<int> Handle(ContarNotificacoesNaoLidasQuery query, CancellationToken c) =>
        await notificacaoRepository.ContarNaoLidasAsync(query.UsuarioId, c);
}