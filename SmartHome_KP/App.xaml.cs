using System.Windows;
using SmartHome_KP.Views;

namespace SmartHome_KP
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var login = new LoginView();
            login.Show();
        }
    }
}