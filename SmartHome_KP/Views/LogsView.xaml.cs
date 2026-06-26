using System.Windows.Controls;
using SmartHome_KP.ViewModels;

namespace SmartHome_KP.Views
{
    public partial class LogsView : UserControl
    {
        public LogsView()
        {
            InitializeComponent();
            DataContext = new LogsViewModel();
        }
    }
}