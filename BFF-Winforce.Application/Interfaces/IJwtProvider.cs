namespace BFF_Winforce.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(string userId, string email, string role);
}
