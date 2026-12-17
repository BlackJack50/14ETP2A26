using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taxiturne.Data;
using Taxiturne.Model.DAL;
using Taxiturne.Model.Interfaces;
using Taxiturne.Services;
using Taxiturne.Utils;
using Taxiturne.Utils.Services;
using Taxiturne.Utils.Services.Interfaces;
using Taxiturne.ViewModel;

namespace Taxiturne
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;

        public App()
        {
            IServiceCollection services = new ServiceCollection();

            var chemins = Chemins.Charger();
            var journal = new Journal(chemins.Journal);
            services.AddSingleton<IJournal>(journal);
            DispatcherUnhandledException += (_, erreur) =>
            {
                journal.Erreur(erreur.Exception);
                erreur.Handled = true;
                MessageBox.Show("Opération impossible. Vérifiez les données et réessayez.",
                    "Taxiturne", MessageBoxButton.OK, MessageBoxImage.Warning);
            };
            var connexion = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
            {
                DataSource = chemins.Base
            };
            services.AddDbContextFactory<ApplicationDbContext>(
                options => options.UseSqlite(connexion.ToString()));

            services.AddSingleton<MainWindow>(provider => new MainWindow
            {
                DataContext = provider.GetRequiredService<MainViewModel>()
            });

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<ConnectUserViewModel>();
            services.AddSingleton<RepartiteurViewModel>();
            services.AddSingleton<SuiviViewModel>();
            services.AddSingleton<IFichierCompteur, FichierCompteur>();
            services.AddSingleton<IAffectationSessionFactory, AffectationSessionFactory>();
            services.AddSingleton<IAuthentificationService, AuthentificationService>();


            services.AddSingleton<IUserDAL, UserDAL>();
            services.AddSingleton<ICourseDAL, CourseDAL>();
            services.AddSingleton<IChauffeurDAL, ChauffeurDAL>();

            services.AddSingleton<ISuiviService, SuiviService>();
            services.AddSingleton<IRepartitionService, RepartitionService>();

            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IUserSessionService, Service>();

            services.AddSingleton<Func<Type, BaseViewModel>>(provider =>
            {
                BaseViewModel ViewModelFactory(Type viewModelType)
                {
                    return (BaseViewModel)
                        provider.GetRequiredService(viewModelType);
                }

                return ViewModelFactory;
            });

            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var contextFactory = _serviceProvider
                .GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

            using (var context = contextFactory.CreateDbContext())
            {
                context.Database.EnsureCreated();
                MiseANiveau.Appliquer(context);
                context.SeedData();
            }

            var mainWindow = _serviceProvider
                .GetRequiredService<MainWindow>();

            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider.Dispose();
            base.OnExit(e);
        }
    }
}
