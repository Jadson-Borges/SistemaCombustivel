using SistemaCombustivel.Domain.Entities;

namespace SistemaCombustivel.Application.Abstractions;

public interface INotificacaoRepository
{
    // Não salva sozinho: quem chama decide quando gravar, para a notificação entrar na mesma transação da ação que a causou.
    Task AdicionarAsync(Notificacao notificacao, CancellationToken c);
    Task<IReadOnlyList<Notificacao>> ListarDoUsuarioAsync(int usuarioId, CancellationToken c);
    Task<Notificacao?> ObterPorIdAsync(int id, CancellationToken c);
    Task<int> ContarNaoLidasAsync(int usuarioId, CancellationToken c);
    Task SalvarAlteracoesAsync(CancellationToken c);
}