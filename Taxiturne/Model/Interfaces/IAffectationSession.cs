namespace Taxiturne.Model.Interfaces
{
    public interface IAffectationSession : IDisposable
    {
        Course? ObtenirCourse(int id);

        Chauffeur? ObtenirChauffeur(int id);

        GrilleTarifaire ChargerGrille();

        void Sauvegarder();
    }

    public interface IAffectationSessionFactory
    {
        IAffectationSession Ouvrir();
    }
}
