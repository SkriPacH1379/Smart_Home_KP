using SmartHome_KP.Data;
using SmartHome_KP.Helpers;
using SmartHome_KP.Models;
using System;

namespace SmartHome_KP.ViewModels
{
    public class DeviceDetailViewModel : BaseViewModel
    {
        private Device _device;

        public Device Device
        {
            get => _device;
            set
            {
                _device = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveCommand { get; }

        public DeviceDetailViewModel(Device device)
        {
            Device = device;
            SaveCommand = new RelayCommand(Save);
        }

        private void Save(object obj)
        {
            using (var db = new SmartHomeContext())
            {
                var dbDevice = db.Devices.Find(Device.ID);

                var log = new DeviceLog
                {
                    DeviceID = Device.ID,
                    UserID = Session.CurrentUser?.ID,
                    EventTime = DateTime.Now,
                    EventType = "UPDATE",
                    OldValue = $"On={dbDevice.IsOn}, Brightness={dbDevice.Brightness}, Temp={dbDevice.Temperature}",
                    NewValue = $"On={Device.IsOn}, Brightness={Device.Brightness}, Temp={Device.Temperature}",
                    Description = "Редактирование устройства",
                    IsSuccess = true
                };

                dbDevice.IsOn = Device.IsOn;
                dbDevice.Brightness = Device.Brightness;
                dbDevice.Temperature = Device.Temperature;

                db.DeviceLogs.Add(log);

                db.SaveChanges();
            }
        }
    }
}