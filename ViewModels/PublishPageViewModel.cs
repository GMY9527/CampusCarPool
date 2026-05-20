using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CampusCarPool.ViewModels
{
    public class PublishPageViewModel : INotifyPropertyChanged
    {
        private string _startAddress = "";
        private string _destination = "";
        private DateTime _departureDate = DateTime.Today;
        private TimeSpan _departureTime = DateTime.Now.TimeOfDay;
        private string _price = "";
        private string _availableSeats = "1";

        public string StartAddress { get => _startAddress; set { _startAddress = value; OnPropertyChanged(); } }
        public string Destination { get => _destination; set { _destination = value; OnPropertyChanged(); } }
        public DateTime DepartureDate { get => _departureDate; set { _departureDate = value; OnPropertyChanged(); } }
        public TimeSpan DepartureTime { get => _departureTime; set { _departureTime = value; OnPropertyChanged(); } }
        public string Price { get => _price; set { _price = value; OnPropertyChanged(); } }
        public string AvailableSeats { get => _availableSeats; set { _availableSeats = value; OnPropertyChanged(); } }

        public DateTime Today => DateTime.Today;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
