
using System.Windows.Controls;
using System.Windows.Input;
using Taxiturne.Services;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    class ConnectUserViewModel : BaseViewModel
    {
        private readonly IAuthentificationService _authentificationService;
        private readonly INavigationService _navigationService;
        private readonly IUserSessionService _userSessionService;

        private readonly IJournal _journal;
        private string _username = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged(nameof(Username));
                    ValidateProperty(nameof(Username), value);
                }
            }
        }

        private const string ChampSecret = "Password";

        public ICommand ConnectCommand { get; }

        public ConnectUserViewModel(
            IAuthentificationService authentificationService,
            INavigationService navigationService,
            IUserSessionService userSessionService, IJournal journal)
        {
            _authentificationService = authentificationService;
            _navigationService = navigationService;
            _userSessionService = userSessionService;
            _journal = journal;

            ConnectCommand = new RelayCommand(
                Connect,
                CanConnect);
        }

        private void Connect(object? parameter)
        {
            if (parameter is not PasswordBox passwordBox)
            {
                AddError(
                    ChampSecret,
                    "Le mot de passe est requis.");

                OnPropertyChanged(nameof(ErrorMessages));
                return;
            }

            var saisie = passwordBox.Password;
            passwordBox.Clear();

            ValidateProperty(nameof(Username), Username);
            ValidateProperty(ChampSecret, saisie);

            if (HasErrors)
            {
                _journal.Avertir("Tentative de connexion échouée.");
                return;
            }

            var user = _authentificationService.Authentifier(
                Username,
                saisie);

            if (user == null)
            {
                AddError(
                    ChampSecret,
                    "Utilisateur ou mot de passe invalide.");

                OnPropertyChanged(nameof(ErrorMessages));
                return;
            }

            _userSessionService.ConnectedUser = user;

            if (user.Role == "Repartiteur")
            {
                _navigationService.NavigateTo<RepartiteurViewModel>();
            }
            else
            {
                _navigationService.NavigateTo<HomeViewModel>();
            }
        }

        private bool CanConnect()
        {
            return !string.IsNullOrWhiteSpace(Username);
        }

        private void ValidateProperty(
            string propertyName,
            string value)
        {
            ClearErrors(propertyName);

            switch (propertyName)
            {
                case nameof(Username):
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        AddError(
                            propertyName,
                            "Le nom d'utilisateur est requis.");
                    }
                    else if (value.Length < 2)
                    {
                        AddError(
                            propertyName,
                            "Le nom d'utilisateur doit contenir au moins 2 caractères.");
                    }
                    break;

                case ChampSecret:
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        AddError(
                            propertyName,
                            "Le mot de passe est requis.");
                    }
                    break;
            }

            OnPropertyChanged(nameof(ErrorMessages));
        }
    }
}
