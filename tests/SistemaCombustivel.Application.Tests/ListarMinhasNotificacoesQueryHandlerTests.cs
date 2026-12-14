using SistemaCombustivel.Application.Notificacoes.Queries.ListarMinhasNotificacoes;
using SistemaCombustivel.Application.Tests.Fakes;

namespace SistemaCombustivel.Application.Tests;

public class ListarMinhasNotificacoesQueryHandlerTests
{
    [Fact]
    public async Task Handle_RetornaSomenteAsNotificacoesDoUsuario()
    {
        var repositorio = new FakeNotificacaoRepository();
        repositorio.Notificacoes.Add(NotificacaoDeTeste.Criar(1, usuarioId: 1, titulo: "Da Maria"));
        repositorio.Notificacoes.Add(NotificacaoDeTeste.Criar(2, usuarioId: 2, titulo: "Do João"));

        var lista = await new ListarMinhasNotificacoesQueryHandler(repositorio)
            .Handle(new ListarMinhasNotificacoesQuery(1), CancellationToken.None);

        Assert.Equal("Da Maria", Assert.Single(lista).Titulo);
    }
}