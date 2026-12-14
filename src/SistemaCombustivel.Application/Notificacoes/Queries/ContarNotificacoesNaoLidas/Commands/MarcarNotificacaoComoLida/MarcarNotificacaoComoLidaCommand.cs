namespace SistemaCombustivel.Application.Notificacoes.Commands.MarcarNotificacaoComoLida;

// UsuarioId é quem está pedindo (vem do cookie), para garantir que só o dono marque.
public record MarcarNotificacaoComoLidaCommand(int NotificacaoId, int UsuarioId);