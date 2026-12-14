namespace SistemaCombustivel.Application.Notificacoes.Queries.ListarMinhasNotificacoes;

public record NotificacaoDto(int Id, string Titulo, string Mensagem, DateTime DataCriacao, bool Lida);