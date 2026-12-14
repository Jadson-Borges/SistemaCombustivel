using SistemaCombustivel.Domain.Entities;

namespace SistemaCombustivel.Application.Tests.Fakes;

public static class NotificacaoDeTeste
{
    // O Id só é definido pelo EF; nos testes usamos reflexão.
    public static Notificacao Criar(int id, int usuarioId, string titulo = "Aviso", bool lida = false)
    {
        var notificacao = new Notificacao(usuarioId, titulo, "Mensagem de teste");
        typeof(Notificacao).GetProperty(nameof(Notificacao.Id))!.SetValue(notificacao, id);
        if (lida) notificacao.MarcarComoLida();
        return notificacao;
    }
}