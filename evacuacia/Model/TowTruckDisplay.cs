using System.ComponentModel;

namespace evacuacia.Models
{
    public class TowTruckDisplay : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public int CapacityKg { get; set; }
        public string PlatformType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusColor { get; set; } = "#7F8C8D";
        public string StorageName { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public int MissionCount { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}