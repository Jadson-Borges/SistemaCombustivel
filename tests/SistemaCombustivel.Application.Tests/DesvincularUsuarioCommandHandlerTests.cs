using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Application.Tests.Fakes;
using SistemaCombustivel.Application.Veiculos.Commands.DesvincularUsuario;

namespace SistemaCombustivel.Application.Tests;

public class DesvincularUsuarioCommandHandlerTests
{
    private readonly FakeVeiculoRepository _veiculos = new();
    private static readonly Solicitante Maria = new(1, false);
    private static readonly Solicitante Admin = new(9, true);

    private DesvincularUsuarioCommandHandler CriarHandler() => new(_veiculos);

    private void PrepararVeiculoComMariaEJoao() =>
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111",
            UsuarioDeTeste.Criar(1, "Maria"), UsuarioDeTeste.Criar(2, "Joao")));

    [Fact]
    public async Task Handle_AdministradorComDoisVinculos_DesvinculaEMarcaExclusao()
    {
        PrepararVeiculoComMariaEJoao();

        var resultado = await CriarHandler().Handle(new DesvincularUsuarioCommand(10, 2, Admin), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Null(_veiculos.Veiculos[0].ObterVinculo(2));
        Assert.Single(_veiculos.VinculosRemovidos);
        Assert.Equal(1, _veiculos.Salvamentos);
    }

    [Fact]
    public async Task Handle_UsuarioComum_RecusaSemAlterarNada()
    {
        PrepararVeiculoComMariaEJoao();

        var resultado = await CriarHandler().Handle(new DesvincularUsuarioCommand(10, 2, Maria), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains("administradores", resultado.Erro);
        Assert.NotNull(_veiculos.Veiculos[0].ObterVinculo(2));
        Assert.Empty(_veiculos.VinculosRemovidos);
    }

    [Fact]
    public async Task Handle_UltimoVinculo_Falha()
    {
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", UsuarioDeTeste.Criar(1, "Maria")));

        var resultado = await CriarHandler().Handle(new DesvincularUsuarioCommand(10, 1, Admin), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.NotNull(_veiculos.Veiculos[0].ObterVinculo(1));
        Assert.Empty(_veiculos.VinculosRemovidos);
    }

    [Fact]
    public async Task Handle_UsuarioNaoVinculado_Falha()
    {
        PrepararVeiculoComMariaEJoao();

        var resultado = await CriarHandler().Handle(new DesvincularUsuarioCommand(10, 99, Admin), CancellationToken.None);

        Assert.False(resultado.Sucesso);
    }
}