namespace Infraestructure.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string userId, string userName);
    }
}
