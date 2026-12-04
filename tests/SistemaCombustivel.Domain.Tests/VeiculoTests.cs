using SistemaCombustivel.Domain.Entities;
using Xunit;

namespace SistemaCombustivel.Domain.Tests;

public class VeiculoTests
{
    [Theory]
    [InlineData("abc-1d23", "ABC1D23")]
    [InlineData(" ABC 1234 ", "ABC1234")]
    public void NormalizarPlaca_RemoveSeparadoresEPadronizaMaiusculas(string entrada, string esperado) =>
        Assert.Equal(esperado, Veiculo.NormalizarPlaca(entrada));

    [Theory]
    [InlineData("ABC1234", true)]
    [InlineData("abc-1d23", true)]
    [InlineData("AB12345", false)]
    [InlineData("", false)]
    public void PlacaEhValida_ReconheceFormatosAntigoEMercosul(string placa, bool esperado) =>
        Assert.Equal(esperado, Veiculo.PlacaEhValida(placa));

    [Fact]
    public void Construtor_DadosValidos_NormalizaPlacaEIniciaKmOficialIgualAoInicial()
    {
        var veiculo = new Veiculo("Carro operacional", "Fiat", "Uno", "abc-1d23", 1500m);

        Assert.Equal("ABC1D23", veiculo.Placa);
        Assert.Equal(1500m, veiculo.KmOficial);
        Assert.True(veiculo.Ativo);
    }

    [Fact]
    public void Construtor_KmInicialNegativo_LancaExcecao() =>
        Assert.Throws<ArgumentException>(() => new Veiculo("Carro", "Fiat", "Uno", "ABC1234", -1m));

    [Fact]
    public void Construtor_PlacaInvalida_LancaExcecao() =>
        Assert.Throws<ArgumentException>(() => new Veiculo("Carro", "Fiat", "Uno", "123", 0m));

    [Fact]
    public void AtualizarDados_NormalizaPlacaEMantemKmInicial()

    {
        var veiculo = new Veiculo("Carro", "Fiat", "Uno", "AAA1111", 1500m);

        veiculo.AtualizarDados("Carro novo", "VW", "Gol", "bbb-2c22");

        Assert.Equal("BBB2C22", veiculo.Placa);
        Assert.Equal("Carro novo", veiculo.Descricao);
        Assert.Equal(1500m, veiculo.KmInicial);
    }

    [Fact]
    public void AtualizarDados_PlacaInvalida_LancaExcecao()
    {
        var veiculo = new Veiculo("Carro", "Fiat", "Uno", "AAA1111", 0m);

        Assert.Throws<ArgumentException>(() => veiculo.AtualizarDados("Carro", "Fiat", "Uno", "123"));
    }
    private static Usuario CriarUsuario(int id, string nome, bool ativo = true)
    {
        var usuario = new Usuario(nome, $"{nome.ToLower()}@teste.com", TipoUsuario.Comum);
        typeof(Usuario).GetProperty(nameof(Usuario.Id))!.SetValue(usuario, id);
        if (!ativo) usuario.Desativar();
        return usuario;
    }

    [Fact]
    public void RemoverUsuario_UnicoVinculo_LancaExcecao()
    {
        var veiculo = new Veiculo("Carro", "Fiat", "Uno", "AAA1111", 0m);
        veiculo.AdicionarUsuario(CriarUsuario(1, "Maria"));

        Assert.Throws<InvalidOperationException>(() => veiculo.RemoverUsuario(1));
    }

    [Fact]
    public void RemoverUsuario_ComOutroVinculo_Remove()
    {
        var veiculo = new Veiculo("Carro", "Fiat", "Uno", "AAA1111", 0m);
        veiculo.AdicionarUsuario(CriarUsuario(1, "Maria"));
        veiculo.AdicionarUsuario(CriarUsuario(2, "Joao"));

        veiculo.RemoverUsuario(1);

        Assert.Null(veiculo.ObterVinculo(1));
        Assert.NotNull(veiculo.ObterVinculo(2));
    }

    [Fact]
    public void TemUsuarioAtivoVinculado_TodosInativos_RetornaFalso()
    {
        var veiculo = new Veiculo("Carro", "Fiat", "Uno", "AAA1111", 0m);
        veiculo.AdicionarUsuario(CriarUsuario(1, "Maria", ativo: false));

        Assert.False(veiculo.TemUsuarioAtivoVinculado());
    }
}