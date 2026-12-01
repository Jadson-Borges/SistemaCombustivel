using SistemaCombustivel.Application.Abstractions;
using SistemaCombustivel.Application.Common;
using SistemaCombustivel.Domain.Entities;

namespace SistemaCombustivel.Application.Veiculos.Commands.EditarVeiculo;

public class EditarVeiculoCommandHandler(IVeiculoRepository veiculoRepository)
{
    public async Task<Resultado> Handle(EditarVeiculoCommand command, CancellationToken c)
    {
        var veiculo = await veiculoRepository.ObterPorIdComUsuariosAsync(command.VeiculoId, c);
        if (veiculo is null ||
            !veiculo.PodeSerGerenciadoPor(command.Solicitante.UsuarioId, command.Solicitante.EhAdministrador))
            return Resultado.Falha("Veículo não encontrado.");

        if (string.IsNullOrWhiteSpace(command.Descricao))
            return Resultado.Falha("Informe a identificação do veículo.");
        if (string.IsNullOrWhiteSpace(command.Marca))
            return Resultado.Falha("Informe a marca do veículo.");
        if (string.IsNullOrWhiteSpace(command.Modelo))
            return Resultado.Falha("Informe o modelo do veículo.");
        if (!Veiculo.PlacaEhValida(command.Placa))
            return Resultado.Falha("Placa inválida. Use o formato ABC1234 ou ABC1D23.");

        var placa = Veiculo.NormalizarPlaca(command.Placa);
        if (await veiculoRepository.ExistePlacaEmOutroVeiculoAsync(placa, veiculo.Id, c))
            return Resultado.Falha("Já existe outro veículo cadastrado com esta placa.");

        veiculo.AtualizarDados(command.Descricao, command.Marca, command.Modelo, placa);
        await veiculoRepository.SalvarAlteracoesAsync(c);

        return Resultado.Ok();
    }
}