using Kode.Application.Common.Models;
using Kode.Application.Features.Auth.DTOs;
using MediatR;

namespace Kode.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Phone
) : IRequest<Result<AuthResponse>>;
