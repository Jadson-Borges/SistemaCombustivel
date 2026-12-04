using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Application.Tests.Fakes;
using SistemaCombustivel.Application.Veiculos.Queries.ListarVinculosVeiculo;

namespace SistemaCombustivel.Application.Tests;

public class ListarVinculosVeiculoQueryHandlerTests
{
    private readonly FakeVeiculoRepository _veiculos = new();
    private readonly FakeUsuarioRepository _usuarios = new();

    private ListarVinculosVeiculoQueryHandler CriarHandler() => new(_veiculos, _usuarios);

    [Fact]
    public async Task Handle_ListaVinculadosEApenasAtivosNaoVinculadosComoDisponiveis()
    {
        var maria = UsuarioDeTeste.Criar(1, "Maria");
        _usuarios.Usuarios.AddRange(new[]
        {
            maria,
            UsuarioDeTeste.Criar(2, "Joao"),
            UsuarioDeTeste.Criar(3, "Pedro", ativo: false)
        });
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", maria));

        var resultado = await CriarHandler().Handle(
            new ListarVinculosVeiculoQuery(10, new Solicitante(9, true)), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Equal(new[] { 1 }, resultado.Valor!.Vinculos.Select(v => v.UsuarioId));
        Assert.Equal(new[] { 2 }, resultado.Valor.UsuariosDisponiveis.Select(u => u.Id));
        Assert.False(resultado.Valor.SemUsuarioAtivoVinculado);
    }

    [Fact]
    public async Task Handle_UsuarioComum_NaoRecebeListaDeUsuariosDisponiveis()
    {
        var maria = UsuarioDeTeste.Criar(1, "Maria");
        _usuarios.Usuarios.AddRange(new[] { maria, UsuarioDeTeste.Criar(2, "Joao") });
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", maria));

        var resultado = await CriarHandler().Handle(
            new ListarVinculosVeiculoQuery(10, new Solicitante(1, false)), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Single(resultado.Valor!.Vinculos);
        Assert.Empty(resultado.Valor.UsuariosDisponiveis);
    }

    [Fact]
    public async Task Handle_TodosVinculadosInativos_SinalizaAviso()
    {
        var maria = UsuarioDeTeste.Criar(1, "Maria", ativo: false);
        _usuarios.Usuarios.Add(maria);
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", maria));

        var resultado = await CriarHandler().Handle(
            new ListarVinculosVeiculoQuery(10, new Solicitante(9, true)), CancellationToken.None);

        Assert.True(resultado.Valor!.SemUsuarioAtivoVinculado);
    }

    [Fact]
    public async Task Handle_SemPermissao_RespondeVeiculoNaoEncontrado()
    {
        var maria = UsuarioDeTeste.Criar(1, "Maria");
        _usuarios.Usuarios.Add(maria);
        _veiculos.Veiculos.Add(VeiculoDeTeste.Criar(10, "AAA1111", maria));

        var resultado = await CriarHandler().Handle(
            new ListarVinculosVeiculoQuery(10, new Solicitante(2, false)), CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Veículo não encontrado.", resultado.Erro);
    }
}