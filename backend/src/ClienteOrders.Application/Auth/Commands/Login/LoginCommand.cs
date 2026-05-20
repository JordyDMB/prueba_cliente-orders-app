namespace ClienteOrders.Application.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password);
