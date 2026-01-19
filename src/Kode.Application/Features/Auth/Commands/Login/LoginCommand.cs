using Kode.Application.Common.Models;
using Kode.Application.Features.Auth.DTOs;
using MediatR;

namespace Kode.Application.Features.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<Result<AuthResponse>>;
