using System.Windows.Controls;
using SmartHome_KP.ViewModels;

namespace SmartHome_KP.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            DataContext = new DashboardViewModel();
        }
    }
}