using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Application.Features.Auth.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(
        IRepository<User> userRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.FirstOrDefaultAsync(
            u => u.Email.ToLower() == request.Email.ToLower(),
            cancellationToken);

        if (user == null)
        {
            return Result.Failure<AuthResponse>("Credenciales inválidas");
        }

        if (!user.IsActive)
        {
            return Result.Failure<AuthResponse>("La cuenta está desactivada");
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result.Failure<AuthResponse>("Credenciales inválidas");
        }

        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role.ToString());

        var response = new AuthResponse(
            token,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.ToString())
        );

        return Result.Success(response);
    }
}
