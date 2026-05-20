using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CampusCarPool.Models;
using CampusCarPool.Services;

namespace CampusCarPool.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Trip> _hotTrips = new();

        public ObservableCollection<Trip> HotTrips
        {
            get => _hotTrips;
            set { _hotTrips = value; OnPropertyChanged(); }
        }

        public MainPageViewModel()
        {
            LoadHotTrips();
        }

        private async void LoadHotTrips()
        {
            var dbService = new DatabaseService(); 
            var trips = await dbService.GetAllTripsAsync();
            HotTrips = new ObservableCollection<Trip>(trips.OrderByDescending(t => t.DepartureTime).Take(5));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
