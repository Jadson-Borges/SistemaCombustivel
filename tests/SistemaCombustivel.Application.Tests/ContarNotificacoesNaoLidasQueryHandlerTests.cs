using SistemaCombustivel.Application.Notificacoes.Queries.ContarNotificacoesNaoLidas;
using SistemaCombustivel.Application.Tests.Fakes;

namespace SistemaCombustivel.Application.Tests;

public class ContarNotificacoesNaoLidasQueryHandlerTests
{
    [Fact]
    public async Task Handle_ContaSomenteNaoLidasDoUsuario()
    {
        var repositorio = new FakeNotificacaoRepository();
        repositorio.Notificacoes.Add(NotificacaoDeTeste.Criar(1, usuarioId: 1));
        repositorio.Notificacoes.Add(NotificacaoDeTeste.Criar(2, usuarioId: 1, lida: true));
        repositorio.Notificacoes.Add(NotificacaoDeTeste.Criar(3, usuarioId: 2));

        var total = await new ContarNotificacoesNaoLidasQueryHandler(repositorio)
            .Handle(new ContarNotificacoesNaoLidasQuery(1), CancellationToken.None);

        Assert.Equal(1, total);
    }
}