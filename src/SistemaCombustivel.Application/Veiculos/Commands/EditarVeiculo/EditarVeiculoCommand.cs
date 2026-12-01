using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.EditarVeiculo;

// Repare: não existe KM inicial aqui. Ele não pode ser alterado por este comando.
public record EditarVeiculoCommand(
    int VeiculoId, string Descricao, string Marca, string Modelo, string Placa, Solicitante Solicitante);