namespace SistemaCombustivel.Domain.Entities
{
    public class Notificacao
    {
        public int Id { get; private set; }
        public int UsuarioId { get; private set; }
        public string Titulo { get; private set; } = string.Empty;
        public string Mensagem { get; private set; } = string.Empty;
        public DateTime DataCriacao { get; private set; }

        // Nulo = não lida. Uma data = lida nesse momento.
        public DateTime? DataLeitura { get; private set; }

        // Propriedade calculada: o EF Core não a mapeia (não existe coluna "Lida").
        public bool Lida => DataLeitura.HasValue;

        protected Notificacao() { }

        public Notificacao(int usuarioId, string titulo, string mensagem)
        {
            if (usuarioId <= 0)
                throw new ArgumentException("Informe o usuário que receberá a notificação.", nameof(usuarioId));
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Informe o título da notificação.", nameof(titulo));
            if (string.IsNullOrWhiteSpace(mensagem))
                throw new ArgumentException("Informe a mensagem da notificação.", nameof(mensagem));

            UsuarioId = usuarioId;
            Titulo = titulo.Trim();
            Mensagem = mensagem.Trim();
            DataCriacao = DateTime.UtcNow;
        }

        // Só registra a primeira leitura: marcar de novo não muda a data.
        public void MarcarComoLida() => DataLeitura ??= DateTime.UtcNow;
    }
}