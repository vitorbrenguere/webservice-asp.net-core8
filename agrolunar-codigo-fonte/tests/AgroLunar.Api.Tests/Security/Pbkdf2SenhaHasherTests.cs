using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Security;
using AgroLunar.Api.Tests.Infraestrutura;

namespace AgroLunar.Api.Tests.Security;

public class Pbkdf2SenhaHasherTests
{
    private readonly Pbkdf2SenhaHasher _hasher = new();

    [Fact]
    public void GerarHash_DepoisVerificar_AceitaSenhaCorretaERecusaErrada()
    {
        var hash = _hasher.GerarHash("Senha@Forte1");

        Assert.True(_hasher.Verificar("Senha@Forte1", hash));
        Assert.False(_hasher.Verificar("senha@forte1", hash));
    }

    [Fact]
    public void GerarHash_MesmaSenha_GeraHashesDiferentes()
    {
        Assert.NotEqual(_hasher.GerarHash("abc"), _hasher.GerarHash("abc")); // salt aleatório
    }

    [Theory]
    [InlineData(0, UsuariosSeed.AdminSenha)]
    [InlineData(1, UsuariosSeed.AgronomoSenha)]
    [InlineData(2, UsuariosSeed.ProdutorSenha)]
    public void HashesDoSeed_CorrespondemAsSenhasDocumentadas(int indice, string senha)
    {
        Assert.True(_hasher.Verificar(senha, DadosIniciais.Usuarios[indice].SenhaHash));
    }

    [Theory]
    [InlineData("")]
    [InlineData("formato-invalido")]
    [InlineData("PBKDF2-SHA256$100000$nao-base64$xx")]
    public void Verificar_HashMalformado_RetornaFalseSemExcecao(string hash)
    {
        Assert.False(_hasher.Verificar("qualquer", hash));
    }
}
