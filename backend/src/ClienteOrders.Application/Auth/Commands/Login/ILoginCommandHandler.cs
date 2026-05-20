using ClienteOrders.Application.Auth.DTOs;

namespace ClienteOrders.Application.Auth.Commands.Login;

public interface ILoginCommandHandler
{
    Task<AuthResponseDto> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default);
}
