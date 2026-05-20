using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CampusCarPool.Models;
using CampusCarPool.Services;

namespace CampusCarPool.ViewModels
{
    public class MyTripsPageViewModel : INotifyPropertyChanged
    {
        private readonly IDatabaseService _dbService;
        private ObservableCollection<Trip> _myTrips = new();

        public ObservableCollection<Trip> MyTrips
        {
            get => _myTrips;
            set { _myTrips = value; OnPropertyChanged(); }
        }

        public MyTripsPageViewModel(IDatabaseService dbService)
        {
            _dbService = dbService;
        }

        public async void LoadMyTrips()
        {
            var trips = await _dbService.GetMyTripsAsync();
            MyTrips = new ObservableCollection<Trip>(trips);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
