using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.AlterarSituacaoVeiculo;

public record AlterarSituacaoVeiculoCommand(int VeiculoId, bool Ativo, Solicitante Solicitante);