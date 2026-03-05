using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Features.Auth.DTOs;
using ECommerce.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _config;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IJwtService jwtService,
        IConfiguration config)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _config = config;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(request.Dto.Email)
            ?? throw new UnauthorizedException("Email veya şifre hatalı.");

        var passwordValid = BCrypt.Net.BCrypt.Verify(request.Dto.Password, user.PasswordHash);
        if (!passwordValid)
            throw new UnauthorizedException("Email veya şifre hatalı.");

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();
        var expiryDays = int.Parse(_config["JwtSettings:RefreshTokenExpiryDays"]!);

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(expiryDays);
        await _userRepository.UpdateAsync(user);

        var expiryMinutes = int.Parse(_config["JwtSettings:AccessTokenExpiryMinutes"]!);
        return new AuthResponseDto(accessToken, refreshToken, expiryMinutes * 60);
    }
}
