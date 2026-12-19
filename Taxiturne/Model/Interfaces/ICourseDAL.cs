namespace Taxiturne.Model.Interfaces
{
    public interface ICourseDAL
    {
        IReadOnlyList<Course> ObtenirCoursesDemandees();

        IReadOnlyList<Course> ObtenirSuivi();
    }
}
