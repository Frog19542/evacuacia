using System.ComponentModel;

namespace evacuacia.Models
{
    public class VehicleDisplay : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Vin { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;

        public string VehicleTypeName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;

        public string CurrentStorageName { get; set; } = string.Empty;
        public string StorageAddress { get; set; } = string.Empty;
        public string RequestStatus { get; set; } = string.Empty;

        public string StatusColor => RequestStatus switch
        {
            "На штрафстоянке" => "#27AE60",
            "В работе" => "#E67E22",
            "Свободен" => "#3498DB",
            _ => "#95A5A6"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}