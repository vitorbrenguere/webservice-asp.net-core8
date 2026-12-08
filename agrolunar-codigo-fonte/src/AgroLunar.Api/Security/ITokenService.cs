using AgroLunar.Api.Domain.Entities;

namespace AgroLunar.Api.Security;

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) GerarToken(Usuario usuario);
}
