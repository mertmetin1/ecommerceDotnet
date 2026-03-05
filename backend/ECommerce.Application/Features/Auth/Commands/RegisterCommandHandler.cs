using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using FluentValidation.Results;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Unit>
{
    private readonly IUserRepository _userRepository;

    public RegisterCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(RegisterCommand request, CancellationToken ct)
    {
        var existing = await _userRepository.GetByEmailAsync(request.Dto.Email);
        if (existing != null)
            throw new ValidationException(new[]
            {
                new ValidationFailure("Email", "Bu email adresi zaten kayıtlı.")
            });

        var user = new User
        {
            FirstName = request.Dto.FirstName,
            LastName = request.Dto.LastName,
            Email = request.Dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Dto.Password, workFactor: 12)
        };

        await _userRepository.AddAsync(user);
        return Unit.Value;
    }
}
