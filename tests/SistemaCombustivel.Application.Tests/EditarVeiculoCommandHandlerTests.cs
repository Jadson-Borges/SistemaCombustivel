using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Application.Tests.Fakes;
using SistemaCombustivel.Application.Veiculos.Commands.EditarVeiculo;

namespace SistemaCombustivel.Application.Tests;

public class EditarVeiculoCommandHandlerTests
{
    private readonly FakeVeiculoRepository _veiculos = new();
    private static readonly Solicitante Maria = new(1, false);
    private static readonly Solicitante Joao = new(2, false);
    private static readonly Solicitante Admin = new(9, true);

    private EditarVeiculoCommandHandler CriarHandler() => new(_veiculos);

    private void PrepararCarroDaMaria() =>
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", UsuarioDeTeste.Criar(1, "Maria")));

    private static EditarVeiculoCommand Comando(Solicitante solicitante, string placa = "bbb-2222") =>
        new(10, "Carro novo", "VW", "Gol", placa, solicitante);

    [Fact]
    public async Task Handle_UsuarioVinculado_AtualizaENormalizaPlaca()
    {
        PrepararCarroDaMaria();

        var resultado = await CriarHandler().Handle(Comando(Maria), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        var veiculo = Assert.Single(_veiculos.Veiculos);
        Assert.Equal("BBB2222", veiculo.Placa);
        Assert.Equal("Carro novo", veiculo.Descricao);
        Assert.Equal(1, _veiculos.Salvamentos);
    }

    [Fact]
    public async Task Handle_UsuarioNaoVinculado_RecusaSemAlterarNada()
    {
        PrepararCarroDaMaria();

        var resultado = await CriarHandler().Handle(Comando(Joao), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Veículo não encontrado.", resultado.Erro);
        Assert.Equal("AAA1111", _veiculos.Veiculos[0].Placa);
        Assert.Equal(0, _veiculos.Salvamentos);
    }

    [Fact]
    public async Task Handle_AdministradorNaoVinculado_Atualiza()
    {
        PrepararCarroDaMaria();

        var resultado = await CriarHandler().Handle(Comando(Admin), CancellationToken.None);

        Assert.True(resultado.Sucesso);
    }

    [Fact]
    public async Task Handle_PlacaDeOutroVeiculo_Falha()
    {
        PrepararCarroDaMaria();
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(11, "CCC3333", UsuarioDeTeste.Criar(2, "Joao")));

        var resultado = await CriarHandler().Handle(Comando(Maria, placa: "ccc-3333"), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("AAA1111", _veiculos.Veiculos[0].Placa);
    }

    [Fact]
    public async Task Handle_MantendoAPropriaPlaca_NaoContaComoDuplicada()
    {
        PrepararCarroDaMaria();

        var resultado = await CriarHandler().Handle(Comando(Maria, placa: "aaa-1111"), CancellationToken.None);

        Assert.True(resultado.Sucesso);
    }
}