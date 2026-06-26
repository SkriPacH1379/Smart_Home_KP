using System.Windows;
using SmartHome_KP.ViewModels;

namespace SmartHome_KP.Views
{
    public partial class LoginView : Window
    {
        private LoginViewModel vm;

        public LoginView()
        {
            InitializeComponent();
            vm = new LoginViewModel();
            DataContext = vm;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            vm.Password = PasswordBox.Password;
        }
    }
}