namespace ClienteOrders.API.Services;

public interface IAuthServiceClient
{
    Task<CurrentUserDto?> GetCurrentUserAsync(string bearerToken, CancellationToken cancellationToken);
}

public sealed record CurrentUserDto(string UserId, string Email, string FullName);
