using SmartHome_KP.Data;
using SmartHome_KP.Helpers;
using SmartHome_KP.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Data.Entity;

namespace SmartHome_KP.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        public ObservableCollection<DeviceCardViewModel> Devices { get; set; }

        public RelayCommand RefreshCommand { get; }
        public RelayCommand AddDeviceCommand { get; }
        public RelayCommand DeleteDeviceCommand { get; }

        public bool IsAdmin => Session.IsAdmin;

        public DashboardViewModel()
        {
            RefreshCommand = new RelayCommand(LoadDevices);
            AddDeviceCommand = new RelayCommand(AddDevice);
            DeleteDeviceCommand = new RelayCommand(DeleteDevice);

            LoadDevices(null);
        }

        private void LoadDevices(object obj)
        {
            using (var db = new SmartHomeContext())
            {
                Devices = new ObservableCollection<DeviceCardViewModel>(
                    db.Devices.ToList().Select(d => new DeviceCardViewModel(d))
                );
                OnPropertyChanged(nameof(Devices));
            }
        }

        private void AddDevice(object obj)
        {
            var window = new Views.AddDeviceView();
            window.DataContext = new AddDeviceViewModel();
            window.ShowDialog();

            LoadDevices(null);
        }

        private void DeleteDevice(object obj)
        {
            var result = MessageBox.Show(
                        "Удалить устройство?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            if (!Session.IsAdmin) return;

            if (obj is DeviceCardViewModel vm)
            {
                using (var db = new SmartHomeContext())
                {
                    var device = db.Devices.Find(vm.Device.ID);
                    if (device == null) return;

                    // 🔥 1. УДАЛЯЕМ ВСЕ СВЯЗАННЫЕ ЛОГИ
                    var logs = db.DeviceLogs
                        .Where(l => l.DeviceID == device.ID)
                        .ToList();

                    db.DeviceLogs.RemoveRange(logs);
                    db.SaveChanges(); // ❗ ОБЯЗАТЕЛЬНО ОТДЕЛЬНО

                    // 🔥 2. СОЗДАЕМ ЛОГ УДАЛЕНИЯ (без DeviceID)
                    db.DeviceLogs.Add(new DeviceLog
                    {
                        DeviceID = null,
                        UserID = Session.CurrentUser.ID,
                        EventType = "DELETE",
                        Description = $"Удалено устройство: {device.Name}",
                        IsSuccess = true,
                        EventTime = DateTime.Now
                    });

                    db.SaveChanges(); // ❗ сохраняем лог

                    // 🔥 3. УДАЛЯЕМ УСТРОЙСТВО
                    db.Devices.Remove(device);
                    db.SaveChanges(); // ❗ финальный save
                }

                LoadDevices(null);

                MessageBox.Show("Устройство удалено");
            }
        }
    }
    
}