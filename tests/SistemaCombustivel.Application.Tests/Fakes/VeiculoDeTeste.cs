using SistemaCombustivel.Domain.Entities;

namespace SistemaCombustivel.Application.Tests.Fakes;

public static class VeiculoDeTeste
{
    public static Veiculo Criar(int id, string placa, params Usuario[] usuariosVinculados)
    {
        var veiculo = new Veiculo($"Veiculo {placa}", "Fiat", "Uno", placa, 1000m);
        typeof(Veiculo).GetProperty(nameof(Veiculo.Id))!.SetValue(veiculo, id);
        foreach (var usuario in usuariosVinculados)
            veiculo.AdicionarUsuario(usuario);
        return veiculo;
    }
}