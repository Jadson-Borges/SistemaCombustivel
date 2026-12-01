namespace SistemaCombustivel.Application.Veiculos.Queries.ObterVeiculo;

public record VeiculoDetalheDto(
    int Id, string Descricao, string Marca, string Modelo, string Placa,
    decimal KmInicial, decimal KmOficial, bool Ativo);