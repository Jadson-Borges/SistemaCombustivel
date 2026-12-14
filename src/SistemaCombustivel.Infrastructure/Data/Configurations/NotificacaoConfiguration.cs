using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaCombustivel.Domain.Entities;

namespace SistemaCombustivel.Infrastructure.Data.Configurations
{
    public class NotificacaoConfiguration : IEntityTypeConfiguration<Notificacao>
    {
        public void Configure(EntityTypeBuilder<Notificacao> builder)
        {
            builder.ToTable("Notificacoes");

            builder.HasKey(n => n.Id);

            builder.Property(n => n.Titulo).IsRequired().HasMaxLength(150);
            builder.Property(n => n.Mensagem).IsRequired().HasMaxLength(500);

            // Ligação com o dono, sem propriedade de navegação na entidade.
            builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(n => n.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Acelera "minhas notificações" e "quantas não lidas".
            builder.HasIndex(n => new { n.UsuarioId, n.DataLeitura });
        }
    }
}