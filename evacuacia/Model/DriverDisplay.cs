using System.ComponentModel;

namespace evacuacia.Models
{
    public class DriverDisplay : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string DriverLicense { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string TowTruckModel { get; set; } = string.Empty;
        public string TowTruckPlate { get; set; } = string.Empty;

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}