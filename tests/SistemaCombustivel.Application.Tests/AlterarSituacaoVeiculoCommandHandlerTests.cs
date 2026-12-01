using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Application.Tests.Fakes;
using SistemaCombustivel.Application.Veiculos.Commands.AlterarSituacaoVeiculo;

namespace SistemaCombustivel.Application.Tests;

public class AlterarSituacaoVeiculoCommandHandlerTests
{
    private readonly FakeVeiculoRepository _veiculos = new();
    private AlterarSituacaoVeiculoCommandHandler CriarHandler() => new(_veiculos);

    [Fact]
    public async Task Handle_UsuarioVinculado_DesativaEReativa()
    {
        var veiculo = VeiculoDeTeste.Criar(10, "AAA1111", UsuarioDeTeste.Criar(1, "Maria"));
        _veiculos.Veiculos.Add(veiculo);
        var maria = new Solicitante(1, false);

        var desativar = await CriarHandler().Handle(new AlterarSituacaoVeiculoCommand(10, false, maria), CancellationToken.None);
        Assert.True(desativar.Sucesso);
        Assert.False(veiculo.Ativo);

        var reativar = await CriarHandler().Handle(new AlterarSituacaoVeiculoCommand(10, true, maria), CancellationToken.None);
        Assert.True(reativar.Sucesso);
        Assert.True(veiculo.Ativo);
    }

    [Fact]
    public async Task Handle_UsuarioNaoVinculado_Recusa()
    {
        var veiculo = VeiculoDeTeste.Criar(10, "AAA1111", UsuarioDeTeste.Criar(1, "Maria"));
        _veiculos.Veiculos.Add(veiculo);

        var resultado = await CriarHandler().Handle(
            new AlterarSituacaoVeiculoCommand(10, false, new Solicitante(2, false)), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.True(veiculo.Ativo);
    }

    [Fact]
    public async Task Handle_JaInativo_Falha()
    {
        var veiculo = VeiculoDeTeste.Criar(10, "AAA1111", UsuarioDeTeste.Criar(1, "Maria"));
        veiculo.Desativar();
        _veiculos.Veiculos.Add(veiculo);

        var resultado = await CriarHandler().Handle(
            new AlterarSituacaoVeiculoCommand(10, false, new Solicitante(1, false)), CancellationToken.None);

        Assert.False(resultado.Sucesso);
    }
}