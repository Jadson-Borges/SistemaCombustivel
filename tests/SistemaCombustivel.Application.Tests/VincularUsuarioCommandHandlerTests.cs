using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Application.Tests.Fakes;
using SistemaCombustivel.Application.Veiculos.Commands.VincularUsuario;

namespace SistemaCombustivel.Application.Tests;

public class VincularUsuarioCommandHandlerTests
{
    private readonly FakeVeiculoRepository _veiculos = new();
    private readonly FakeUsuarioRepository _usuarios = new();
    private static readonly Solicitante Maria = new(1, false);
    private static readonly Solicitante Admin = new(9, true);

    private VincularUsuarioCommandHandler CriarHandler() => new(_veiculos, _usuarios);

    public VincularUsuarioCommandHandlerTests()
    {
        var maria = UsuarioDeTeste.Criar(1, "Maria");
        _usuarios.Usuarios.Add(maria);
        _usuarios.Usuarios.Add(UsuarioDeTeste.Criar(2, "Joao"));
        _usuarios.Usuarios.Add(UsuarioDeTeste.Criar(3, "Pedro", ativo: false));
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", maria));
    }

    [Fact]
    public async Task Handle_AdministradorVinculaUsuarioAtivo_Sucesso()
    {
        var resultado = await CriarHandler().Handle(new VincularUsuarioCommand(10, 2, Admin), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(_veiculos.Veiculos[0].ObterVinculo(2));
        Assert.Equal(1, _veiculos.Salvamentos);
    }

    [Fact]
    public async Task Handle_UsuarioComumVinculado_RecusaPedindoUmAdministrador()
    {
        var resultado = await CriarHandler().Handle(new VincularUsuarioCommand(10, 2, Maria), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains("administradores", resultado.Erro);
        Assert.Null(_veiculos.Veiculos[0].ObterVinculo(2));
        Assert.Equal(0, _veiculos.Salvamentos);
    }

    [Fact]
    public async Task Handle_UsuarioInativo_Recusa()
    {
        var resultado = await CriarHandler().Handle(new VincularUsuarioCommand(10, 3, Admin), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Null(_veiculos.Veiculos[0].ObterVinculo(3));
    }

    [Fact]
    public async Task Handle_UsuarioJaVinculado_Falha()
    {
        var resultado = await CriarHandler().Handle(new VincularUsuarioCommand(10, 1, Admin), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Single(_veiculos.Veiculos[0].Usuarios);
    }

    [Fact]
    public async Task Handle_SolicitanteSemPermissao_RespondeVeiculoNaoEncontrado()
    {
        var resultado = await CriarHandler().Handle(
            new VincularUsuarioCommand(10, 2, new Solicitante(2, false)), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Veículo não encontrado.", resultado.Erro);
    }
}