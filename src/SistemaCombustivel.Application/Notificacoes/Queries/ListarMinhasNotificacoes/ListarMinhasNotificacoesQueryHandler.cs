using SistemaCombustivel.Application.Abstractions;

namespace SistemaCombustivel.Application.Notificacoes.Queries.ListarMinhasNotificacoes;

public class ListarMinhasNotificacoesQueryHandler(INotificacaoRepository notificacaoRepository)
{
    // O repositório já devolve só as notificações do usuário, da mais nova para a mais antiga.
    public async Task<IReadOnlyList<NotificacaoDto>> Handle(ListarMinhasNotificacoesQuery query, CancellationToken c)
    {
        var notificacoes = await notificacaoRepository.ListarDoUsuarioAsync(query.UsuarioId, c);

        return notificacoes
            .Select(n => new NotificacaoDto(n.Id, n.Titulo, n.Mensagem, n.DataCriacao, n.Lida))
            .ToList();
    }
}