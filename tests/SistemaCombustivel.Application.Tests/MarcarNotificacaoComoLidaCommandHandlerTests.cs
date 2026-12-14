using SistemaCombustivel.Application.Notificacoes.Commands.MarcarNotificacaoComoLida;
using SistemaCombustivel.Application.Tests.Fakes;

namespace SistemaCombustivel.Application.Tests;

public class MarcarNotificacaoComoLidaCommandHandlerTests
{
    private readonly FakeNotificacaoRepository _repositorio = new();

    public MarcarNotificacaoComoLidaCommandHandlerTests() =>
        _repositorio.Notificacoes.Add(NotificacaoDeTeste.Criar(10, usuarioId: 1));

    private MarcarNotificacaoComoLidaCommandHandler CriarHandler() => new(_repositorio);

    [Fact]
    public async Task Handle_Dono_MarcaComoLida()
    {
        var resultado = await CriarHandler().Handle(new MarcarNotificacaoComoLidaCommand(10, 1), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.True(_repositorio.Notificacoes[0].Lida);
        Assert.Equal(1, _repositorio.Salvamentos);
    }

    [Fact]
    public async Task Handle_OutroUsuario_RecusaSemMarcar()
    {
        var resultado = await CriarHandler().Handle(new MarcarNotificacaoComoLidaCommand(10, 2), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Notificação não encontrada.", resultado.Erro);
        Assert.False(_repositorio.Notificacoes[0].Lida);
        Assert.Equal(0, _repositorio.Salvamentos);
    }

    [Fact]
    public async Task Handle_NotificacaoInexistente_TemMesmaRespostaDeOutroUsuario()
    {
        var resultado = await CriarHandler().Handle(new MarcarNotificacaoComoLidaCommand(99, 1), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Notificação não encontrada.", resultado.Erro);
    }
}