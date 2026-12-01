using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Application.Tests.Fakes;
using SistemaCombustivel.Application.Veiculos.Queries.ObterVeiculo;

namespace SistemaCombustivel.Application.Tests;

public class ObterVeiculoQueryHandlerTests
{
    private readonly FakeVeiculoRepository _veiculos = new();

    public ObterVeiculoQueryHandlerTests() =>
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", UsuarioDeTeste.Criar(1, "Maria")));

    [Fact]
    public async Task Handle_UsuarioVinculado_RetornaDetalhe()
    {
        var resultado = await new ObterVeiculoQueryHandler(_veiculos).Handle(
            new ObterVeiculoQuery(10, new Solicitante(1, false)), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Equal("AAA1111", resultado.Valor!.Placa);
    }

    [Fact]
    public async Task Handle_SemPermissao_TemMesmaRespostaDeVeiculoInexistente()
    {
        var handler = new ObterVeiculoQueryHandler(_veiculos);

        var semPermissao = await handler.Handle(new ObterVeiculoQuery(10, new Solicitante(2, false)), CancellationToken.None);
        var inexistente = await handler.Handle(new ObterVeiculoQuery(99, new Solicitante(2, false)), CancellationToken.None);

        Assert.False(semPermissao.Sucesso);
        Assert.Equal(inexistente.Erro, semPermissao.Erro);
    }
}