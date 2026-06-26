using SmartHome_KP.Data;
using SmartHome_KP.Helpers;
using SmartHome_KP.Models;
using System.Linq;
using System.Windows;
using SmartHome_KP.Views;

namespace SmartHome_KP.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _login;
        private string _password;

        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(LoginUser);
        }

        private void LoginUser(object obj)
        {
            using (var db = new SmartHomeContext())
            {
                var hash = PasswordHelper.Hash(Password);

                var user = db.Users.FirstOrDefault(u =>
                    u.Login == Login && u.PasswordHash == hash);

                if (user != null)
                {
                    Session.CurrentUser = user;

                    MessageBox.Show("Успешный вход");

                    var main = new MainWindow();
                    main.Show();

                    Application.Current.Windows[0]?.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
        }
    }
}