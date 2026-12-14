using SistemaCombustivel.Domain.Entities;
using Xunit;

namespace SistemaCombustivel.Domain.Tests;

public class NotificacaoTests
{
    [Fact]
    public void Construtor_DadosValidos_IniciaNaoLida()
    {
        var notificacao = new Notificacao(5, " Título ", " Mensagem ");

        Assert.Equal(5, notificacao.UsuarioId);
        Assert.Equal("Título", notificacao.Titulo);
        Assert.Equal("Mensagem", notificacao.Mensagem);
        Assert.False(notificacao.Lida);
        Assert.Null(notificacao.DataLeitura);
    }

    [Fact]
    public void Construtor_TituloVazio_LancaExcecao() =>
        Assert.Throws<ArgumentException>(() => new Notificacao(5, " ", "Mensagem"));

    [Fact]
    public void Construtor_UsuarioInvalido_LancaExcecao() =>
        Assert.Throws<ArgumentException>(() => new Notificacao(0, "Título", "Mensagem"));

    [Fact]
    public void MarcarComoLida_RegistraAPrimeiraLeituraEMantemNasProximas()
    {
        var notificacao = new Notificacao(5, "Título", "Mensagem");

        notificacao.MarcarComoLida();
        var primeiraLeitura = notificacao.DataLeitura;
        notificacao.MarcarComoLida();

        Assert.True(notificacao.Lida);
        Assert.Equal(primeiraLeitura, notificacao.DataLeitura);
    }
}