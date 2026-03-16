using INV.Domain.Tokens;
namespace INV.Repositorie.Tokens;

public interface ITokenStorage
{
    Task<int> InsertRefreshToken(RefreshToken token);
    Task<RefreshToken?> SelectRefreshTokenByToken(string token);
    Task<int> UpdateRefreshToken(RefreshToken token);
}
