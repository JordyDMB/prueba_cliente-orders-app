using ClienteOrders.Application.Auth.DTOs;
using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;

namespace ClienteOrders.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRegisterCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IValidator<RegisterCommand> _validator;

    public RegisterCommandHandler(
        IAppDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IValidator<RegisterCommand> validator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _validator = validator;
    }

    public async Task<AuthResponseDto> HandleAsync(
        RegisterCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.Errors);
        }

        var email = command.Email.Trim().ToLowerInvariant();
        var emailAlreadyExists = await _context.Users
            .AnyAsync(user => user.Email == email, cancellationToken);

        if (emailAlreadyExists)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var user = new User
        {
            Email = email,
            FullName = command.FullName.Trim(),
            PasswordHash = _passwordHasher.Hash(command.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto(
            user.Id,
            user.Email,
            user.FullName,
            _jwtTokenService.GenerateToken(user));
    }
}
