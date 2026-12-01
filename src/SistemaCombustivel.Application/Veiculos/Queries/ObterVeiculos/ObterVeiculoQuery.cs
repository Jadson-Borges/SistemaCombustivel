using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Queries.ObterVeiculo;

public record ObterVeiculoQuery(int VeiculoId, Solicitante Solicitante);