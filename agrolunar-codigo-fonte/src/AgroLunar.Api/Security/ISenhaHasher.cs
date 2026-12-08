namespace AgroLunar.Api.Security;

public interface ISenhaHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hashArmazenado);
}
