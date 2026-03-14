using INV.Domain.Tokens;
namespace INV.Repositorie.Tokens;

public interface ITokenStorage
{
    Task<bool> InsertRefreshToken(RefreshToken token);
    Task<RefreshToken?> SelectRefreshTokenByToken(string token);
    Task<bool> UpdateRefreshToken(RefreshToken token);
}
