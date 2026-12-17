
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Services;

namespace Taxiturne.Tests
{
    public class AuthentificationServiceTests
    {
        private readonly Mock<IUserDAL> _userDAL;
        private readonly AuthentificationService _service;

        public AuthentificationServiceTests()
        {
            _userDAL = new Mock<IUserDAL>(MockBehavior.Strict);

            _service = new AuthentificationService(
                _userDAL.Object);
        }

        [Theory]
        [InlineData(null, "simulation")]
        [InlineData("", "simulation")]
        [InlineData("   ", "simulation")]
        [InlineData("mtremblay", null)]
        [InlineData("mtremblay", "")]
        [InlineData("mtremblay", "   ")]
        [InlineData("m", "simulation")]
        public void Authentifier_ChampsInvalides_RefuseSansConsulterDAL(
            string? username,
            string? password)
        {
            var resultat = _service.Authentifier(
                username, password);

            Assert.Null(resultat);

            _userDAL.Verify(
                d => d.FindByUsernameAndPassword(
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public void Authentifier_IdentifiantsValides_RetourneUtilisateur()
        {
            var utilisateur = new User
            {
                Id = 1,
                Prenom = "Marc",
                Nom = "Tremblay",
                Username = "mtremblay",
                Role = "Repartiteur"
            };

            _userDAL.Setup(d =>
                    d.FindByUsernameAndPassword(
                        "mtremblay",
                        "simulation"))
                .Returns(utilisateur);

            var resultat = _service.Authentifier(
                "mtremblay",
                "simulation");

            Assert.NotNull(resultat);
            Assert.Same(utilisateur, resultat);
            Assert.Equal("Repartiteur", resultat.Role);

            _userDAL.Verify(
                d => d.FindByUsernameAndPassword(
                    "mtremblay",
                    "simulation"),
                Times.Once);
        }

        [Theory]
        [InlineData("mtremblay", "mauvaisMotDePasse")]
        [InlineData("utilisateurInconnu", "simulation")]
        [InlineData("inconnu", "mauvaisMotDePasse")]
        public void Authentifier_IdentifiantsInvalides_RetourneNull(
            string username,
            string password)
        {
            _userDAL.Setup(d =>
                    d.FindByUsernameAndPassword(
                        username,
                        password))
                .Returns((User?)null);

            var resultat = _service.Authentifier(
                username,
                password);

            Assert.Null(resultat);

            _userDAL.Verify(
                d => d.FindByUsernameAndPassword(
                    username,
                    password),
                Times.Once);
        }
    }
}
