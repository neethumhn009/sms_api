using SMSystem.Entity.Security;

namespace SMSystem.Services.Service.TokenService
{
    public interface ITokenService
    {
        string CreateToken(Applicationuser user);
    }
}
