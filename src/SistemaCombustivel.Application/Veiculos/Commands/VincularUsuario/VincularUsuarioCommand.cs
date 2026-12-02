using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.VincularUsuario;

public record VincularUsuarioCommand(int VeiculoId, int UsuarioIdAVincular, Solicitante Solicitante);