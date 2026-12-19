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

            var chemins = ChargerConfiguration();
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

        private static Chemins ChargerConfiguration()
        {
            try
            {
                return Chemins.Charger();
            }
            catch (Exception erreur)
            {
                var dossier = Path.Combine(Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData), "Taxiturne");
                Directory.CreateDirectory(dossier);
                var journal = Path.Combine(dossier, "Taxiturne.log");
                new Journal(journal).Erreur(erreur);
                MessageBox.Show("Configuration inaccessible. Taxiturne utilisera les chemins par défaut.",
                    "Taxiturne", MessageBoxButton.OK, MessageBoxImage.Warning);
                return new Chemins(Path.Combine(dossier, "Taxiturne.db"), journal);
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var contextFactory = _serviceProvider
                .GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

            while (true)
            {
                try
                {
                    using var context = contextFactory.CreateDbContext();
                    context.Database.EnsureCreated();
                    MiseANiveau.Appliquer(context);
                    context.SeedData();
                    break;
                }
                catch (Exception erreur)
                {
                    _serviceProvider.GetRequiredService<IJournal>().Erreur(erreur);
                    var choix = MessageBox.Show(
                        "Impossible d’ouvrir la base. Vérifiez son accès puis cliquez sur OK pour réessayer.",
                        "Taxiturne", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (choix == MessageBoxResult.Cancel)
                    {
                        Shutdown();
                        return;
                    }
                }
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
