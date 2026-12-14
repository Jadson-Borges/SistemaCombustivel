using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Domain.Entities;

namespace SistemaCombustivel.Application.Tests.Fakes;

public class FakeNotificacaoRepository : INotificacaoRepository
{
    public List<Notificacao> Notificacoes { get; } = new();
    public int Salvamentos { get; private set; }

    public Task AdicionarAsync(Notificacao notificacao, CancellationToken c)
    {
        Notificacoes.Add(notificacao);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Notificacao>> ListarDoUsuarioAsync(int usuarioId, CancellationToken c) =>
        Task.FromResult<IReadOnlyList<Notificacao>>(
            Notificacoes.Where(n => n.UsuarioId == usuarioId).OrderByDescending(n => n.DataCriacao).ToList());

    public Task<Notificacao?> ObterPorIdAsync(int id, CancellationToken c) =>
        Task.FromResult(Notificacoes.FirstOrDefault(n => n.Id == id));

    public Task<int> ContarNaoLidasAsync(int usuarioId, CancellationToken c) =>
        Task.FromResult(Notificacoes.Count(n => n.UsuarioId == usuarioId && !n.Lida));

    public Task SalvarAlteracoesAsync(CancellationToken c)
    {
        Salvamentos++;
        return Task.CompletedTask;
    }
}