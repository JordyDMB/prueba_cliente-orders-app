namespace ClienteOrders.Application.Auth.DTOs;

public record AuthResponseDto(
    Guid UserId,
    string Email,
    string FullName,
    string Token);
