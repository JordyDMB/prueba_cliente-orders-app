using ClienteOrders.Domain.Entities;

namespace ClienteOrders.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
