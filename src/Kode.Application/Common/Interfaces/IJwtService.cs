namespace Kode.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string role);
    (bool isValid, Guid? userId, string? email, string? role) ValidateToken(string token);
}
