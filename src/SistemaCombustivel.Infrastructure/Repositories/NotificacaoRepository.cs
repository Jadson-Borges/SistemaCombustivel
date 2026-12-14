using Microsoft.EntityFrameworkCore;
using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Domain.Entities;
using SistemaCombustivel.Infrastructure.Data;

namespace SistemaCombustivel.Infrastructure.Repositories
{
    public class NotificacaoRepository : INotificacaoRepository
    {
        private readonly AppDbContext _context;

        public NotificacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Notificacao notificacao, CancellationToken c) =>
            await _context.Notificacoes.AddAsync(notificacao, c);

        public async Task<IReadOnlyList<Notificacao>> ListarDoUsuarioAsync(int usuarioId, CancellationToken c) =>
            await _context.Notificacoes.AsNoTracking()
                .Where(n => n.UsuarioId == usuarioId)
                .OrderByDescending(n => n.DataCriacao)
                .Take(100)
                .ToListAsync(c);

        public async Task<Notificacao?> ObterPorIdAsync(int id, CancellationToken c) =>
            await _context.Notificacoes.FirstOrDefaultAsync(n => n.Id == id, c);

        // Em consultas ao banco usamos DataLeitura == null: a propriedade "Lida" é calculada e o EF não a traduz para SQL.
        public async Task<int> ContarNaoLidasAsync(int usuarioId, CancellationToken c) =>
            await _context.Notificacoes.CountAsync(n => n.UsuarioId == usuarioId && n.DataLeitura == null, c);

        public async Task SalvarAlteracoesAsync(CancellationToken c) =>
            await _context.SaveChangesAsync(c);
    }
}