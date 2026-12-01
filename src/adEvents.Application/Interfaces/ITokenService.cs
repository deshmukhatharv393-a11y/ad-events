namespace adEvents.Application.Interfaces;

public interface ITokenService
{
    string CreateToken(string userId, string email, string fullName, IEnumerable<string> roles);
}