using Microsoft.Extensions.DependencyInjection;
using SistemaCombustivel.Application.Identity;
using SistemaCombustivel.Application.Usuarios.Commands.CriarAdministradorInicial;
using SistemaCombustivel.Application.Usuarios.Commands.CriarUsuario;
using SistemaCombustivel.Application.Usuarios.Commands.DesativarUsuario;
using SistemaCombustivel.Application.Usuarios.Commands.LoginUsuario;
using SistemaCombustivel.Application.Usuarios.Commands.LogoutUsuario;
using SistemaCombustivel.Application.Usuarios.Commands.ReativarUsuario;
using SistemaCombustivel.Application.Usuarios.Queries.ListarUsuarios;
using SistemaCombustivel.Application.Veiculos.Commands.CadastrarVeiculo;
using SistemaCombustivel.Application.Veiculos.Queries.ListarVeiculos;
using SistemaCombustivel.Application.Veiculos.Commands.AlterarSituacaoVeiculo;
using SistemaCombustivel.Application.Veiculos.Commands.EditarVeiculo;
using SistemaCombustivel.Application.Veiculos.Queries.ObterVeiculo;
using SistemaCombustivel.Application.Veiculos.Commands.DesvincularUsuario;
using SistemaCombustivel.Application.Veiculos.Commands.VincularUsuario;
using SistemaCombustivel.Application.Veiculos.Queries.ListarVinculosVeiculo;
using SistemaCombustivel.Application.Notificacoes.Commands.MarcarNotificacaoComoLida;
using SistemaCombustivel.Application.Notificacoes.Queries.ContarNotificacoesNaoLidas;
using SistemaCombustivel.Application.Notificacoes.Queries.ListarMinhasNotificacoes;

namespace SistemaCombustivel.Application
{
    public static class ConfigureApplicationExtension
    {
        extension(IServiceCollection serviceCollection)
        {
            public IServiceCollection ConfigurarApplication()
            {
                serviceCollection.AddTransient<BuscarUserQueryHandler>();
                serviceCollection.AddTransient<CriarUsuarioCommandHandler>();               
                serviceCollection.AddTransient<CriarAdministradorInicialCommandHandler>();
                serviceCollection.AddTransient<LoginUsuarioCommandHandler>();
                serviceCollection.AddTransient<LogoutUsuarioCommandHandler>();
                serviceCollection.AddTransient<ListarUsuariosQueryHandler>();
                serviceCollection.AddTransient<DesativarUsuarioCommandHandler>();
                serviceCollection.AddTransient<ReativarUsuarioCommandHandler>();
                serviceCollection.AddTransient<CadastrarVeiculoCommandHandler>();
                serviceCollection.AddTransient<ListarVeiculosQueryHandler>();
                serviceCollection.AddTransient<ObterVeiculoQueryHandler>();
                serviceCollection.AddTransient<EditarVeiculoCommandHandler>();
                serviceCollection.AddTransient<AlterarSituacaoVeiculoCommandHandler>();
                serviceCollection.AddTransient<ListarVinculosVeiculoQueryHandler>();
                serviceCollection.AddTransient<VincularUsuarioCommandHandler>();
                serviceCollection.AddTransient<DesvincularUsuarioCommandHandler>();
                serviceCollection.AddTransient<ListarMinhasNotificacoesQueryHandler>();
                serviceCollection.AddTransient<ContarNotificacoesNaoLidasQueryHandler>();
                serviceCollection.AddTransient<MarcarNotificacaoComoLidaCommandHandler>();

                return serviceCollection;
            }
        }
    }
}