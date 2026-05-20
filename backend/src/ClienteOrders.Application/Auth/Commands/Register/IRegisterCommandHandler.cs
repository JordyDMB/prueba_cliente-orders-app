using ClienteOrders.Application.Auth.DTOs;

namespace ClienteOrders.Application.Auth.Commands.Register;

public interface IRegisterCommandHandler
{
    Task<AuthResponseDto> HandleAsync(RegisterCommand command, CancellationToken cancellationToken = default);
}
