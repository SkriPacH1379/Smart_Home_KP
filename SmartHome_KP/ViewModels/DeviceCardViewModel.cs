using SmartHome_KP.Data;
using SmartHome_KP.Helpers;
using SmartHome_KP.Models;
using System;
using System.Windows.Threading;

namespace SmartHome_KP.ViewModels
{
    public class DeviceCardViewModel : BaseViewModel
    {
        public Device Device { get; set; }

        public RelayCommand ToggleCommand { get; }
        public RelayCommand OpenDetailsCommand { get; }

        private DispatcherTimer _timer;
        private Random _random = new Random();

        public DeviceCardViewModel(Device device)
        {
            Device = device;

            ToggleCommand = new RelayCommand(Toggle);
            OpenDetailsCommand = new RelayCommand(OpenDetails);

            // 🔥 начальная температура
            Device.Temperature = _random.Next(18, 25);

            // 🔥 таймер обновления температуры
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(2);

            _timer.Tick += (s, e) =>
            {
                if (Device.Temperature == null)
                    Device.Temperature = 20;

                Device.Temperature += (decimal)(_random.NextDouble() * 2 - 1);

                if (Device.Temperature < 16) Device.Temperature = 16;
                if (Device.Temperature > 30) Device.Temperature = 30;

                OnPropertyChanged(nameof(Device));
            };

            _timer.Start();
        }

        private void Toggle(object obj)
        {
            if (!Session.IsAdmin) return;

            using (var db = new SmartHomeContext())
            {
                var device = db.Devices.Find(Device.ID);

                bool oldValue = device.IsOn ?? false;
                device.IsOn = !oldValue;

                db.DeviceLogs.Add(new DeviceLog
                {
                    DeviceID = device.ID,
                    UserID = Session.CurrentUser?.ID,
                    EventType = "TOGGLE",
                    OldValue = oldValue.ToString(),
                    NewValue = device.IsOn.ToString(),
                    Description = "Переключение устройства",
                    IsSuccess = true,
                    EventTime = DateTime.Now
                });

                db.SaveChanges();

                Device.IsOn = device.IsOn;
                OnPropertyChanged(nameof(Device));
            }
        }

        private void OpenDetails(object obj)
        {
            var window = new Views.DeviceDetailView();
            window.DataContext = new DeviceDetailViewModel(Device);
            window.ShowDialog();
        }
    }
}