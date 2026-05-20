namespace ClienteOrders.Application.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FullName);
