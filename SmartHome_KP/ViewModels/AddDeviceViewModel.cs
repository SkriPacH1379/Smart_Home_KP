using SmartHome_KP.Data;
using SmartHome_KP.Helpers;
using SmartHome_KP.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace SmartHome_KP.ViewModels
{
    public class AddDeviceViewModel : BaseViewModel
    {
        public string Name { get; set; }

        public ObservableCollection<DeviceType> Types { get; set; }
        public ObservableCollection<Room> Rooms { get; set; }

        public RelayCommand AddRoomCommand { get; }
        public RelayCommand AddTypeCommand { get; }

        private DeviceType _selectedType;
        public DeviceType SelectedType
        {
            get => _selectedType;
            set
            {
                _selectedType = value;
                OnPropertyChanged();
            }
        }

        private Room _selectedRoom;

        public Room SelectedRoom
        {
            get => _selectedRoom;   
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand SaveCommand { get; }

        public AddDeviceViewModel()
        {
            using (var db = new SmartHomeContext())
            {
                Types = new ObservableCollection<DeviceType>(db.DeviceTypes.ToList());
                Rooms = new ObservableCollection<Room>(db.Rooms.ToList());
                AddRoomCommand = new RelayCommand(AddRoom);
                AddTypeCommand = new RelayCommand(AddType);
            }


            SaveCommand = new RelayCommand(Save);
        }

        private void AddRoom(object obj)
        {
            if (!Session.IsAdmin) return;

            var dialog = new Views.InputDialog("Введите название комнаты");

            if (dialog.ShowDialog() == true)
            {
                string name = dialog.Value;

                if (string.IsNullOrWhiteSpace(name))
                    return;

                using (var db = new SmartHomeContext())
                {
                    var room = new Room
                    {
                        Name = name,
                        UserID = Session.CurrentUser.ID // 🔥 ВАЖНО
                    };
                    db.Rooms.Add(room);
                    db.SaveChanges();

                    Rooms.Add(room);
                }
            }
        }

        private void AddType(object obj)
        {
            if (!Session.IsAdmin) return;

            var dialog = new Views.InputDialog("Введите тип устройства");

            if (dialog.ShowDialog() == true)
            {
                string name = dialog.Value;

                if (string.IsNullOrWhiteSpace(name))
                    return;

                using (var db = new SmartHomeContext())
                {
                    var type = new DeviceType { Name = name };
                    db.DeviceTypes.Add(type);
                    db.SaveChanges();

                    Types.Add(type);
                }
            }
        }

        private void Save(object obj)
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                SelectedType == null ||
                SelectedRoom == null)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            using (var db = new SmartHomeContext())
            {
                var device = new Device
                {
                    Name = Name,
                    TypeID = SelectedType.ID,
                    RoomID = SelectedRoom.ID,
                    IsOnline = true,
                    CreatedAt = DateTime.Now
                };

                db.Devices.Add(device);
                db.SaveChanges();

                db.DeviceLogs.Add(new DeviceLog
                {
                    DeviceID = device.ID,
                    UserID = Session.CurrentUser.ID,
                    EventType = "CREATE",
                    Description = "Создание устройства",
                    IsSuccess = true,
                    EventTime = DateTime.Now
                });

                db.SaveChanges();
            }

            MessageBox.Show("Устройство добавлено");

            if (obj is Window w)
                w.Close();
        }
    }
}