using SmartHome_KP.Data;
using SmartHome_KP.Helpers;
using SmartHome_KP.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace SmartHome_KP.ViewModels
{
    public class LogsViewModel : BaseViewModel
    {
        private ObservableCollection<DeviceLog> _logs;

        public ObservableCollection<DeviceLog> Logs
        {
            get => _logs;
            set
            {
                _logs = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand RefreshCommand { get; }

        public LogsViewModel()
        {
            RefreshCommand = new RelayCommand(LoadLogs);
            LoadLogs(null);
        }

        private void LoadLogs(object obj)
        {
            using (var db = new SmartHomeContext())
            {
                Logs = new ObservableCollection<DeviceLog>(
                    db.DeviceLogs
                    .OrderByDescending(l => l.EventTime)
                    .ToList()
                );
            }
        }
    }
}