using ClienteOrders.Application.Auth.DTOs;
using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;
using UnauthorizedException = ClienteOrders.Application.Common.Exceptions.UnauthorizedException;

namespace ClienteOrders.Application.Auth.Commands.Login;

public class LoginCommandHandler : ILoginCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IValidator<LoginCommand> _validator;

    public LoginCommandHandler(
        IAppDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IValidator<LoginCommand> validator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _validator = validator;
    }

    public async Task<AuthResponseDto> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.Errors);
        }

        var email = command.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return new AuthResponseDto(
            user.Id,
            user.Email,
            user.FullName,
            _jwtTokenService.GenerateToken(user));
    }
}
