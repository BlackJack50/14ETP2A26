using Taxiturne.Model.Interfaces;
using Taxiturne.Services;

namespace Taxiturne.Tests;

public class SecuriteTests
{
    [Fact]
    public void LeSelVarieEtLaVerificationRefuseUneEmpreinteInvalide()
    {
        var secret = Guid.NewGuid().ToString();
        var empreinte = MotDePasse.Hacher(secret);
        Assert.NotEqual(empreinte, MotDePasse.Hacher(secret));
        Assert.True(MotDePasse.Verifier(secret, empreinte));
        Assert.False(MotDePasse.Verifier(secret + "x", empreinte));
        Assert.False(MotDePasse.Verifier(secret, MotDePasse.Prefixe + "???"));
    }

    [Fact]
    public void EchecDeConnexion_AvertissementSansIdentifiants()
    {
        var journal = new Mock<IJournal>();
        var service = new AuthentificationService(Mock.Of<IUserDAL>(), journal.Object);
        Assert.Null(service.Authentifier("inconnu", "essai"));
        journal.Verify(j => j.Avertir("Tentative de connexion échouée."), Times.Once);
    }
}
