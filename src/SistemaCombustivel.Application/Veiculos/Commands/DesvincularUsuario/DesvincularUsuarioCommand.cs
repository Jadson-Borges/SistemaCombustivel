using SistemaCombustivel.Application.Common;

namespace SistemaCombustivel.Application.Veiculos.Commands.DesvincularUsuario;

public record DesvincularUsuarioCommand(int VeiculoId, int UsuarioIdADesvincular, Solicitante Solicitante);