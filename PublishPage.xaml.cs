using CampusCarPool.Models;
using CampusCarPool.Services;
using CampusCarPool.ViewModels;

namespace CampusCarPool;

public partial class PublishPage : ContentPage
{
    private readonly IDatabaseService _dbService;
    private readonly ILocationService _locationService;
    private readonly PublishPageViewModel _viewModel;

    
    public PublishPage()
    {
        InitializeComponent();
        
        _dbService = MauiProgram.ServiceProvider!.GetRequiredService<IDatabaseService>();
        _locationService = MauiProgram.ServiceProvider!.GetRequiredService<ILocationService>();
        _viewModel = new PublishPageViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var addr = await _locationService.GetCurrentAddressAsync();
        if (!string.IsNullOrEmpty(addr))
            _viewModel.StartAddress = addr;
    }

    private async void OnPublishClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_viewModel.Destination))
        {
            await DisplayAlert("Prompt", "please enter the destination", "OK");
            return;
        }

        var trip = new Trip
        {
            Route = $"{_viewModel.StartAddress} → {_viewModel.Destination}",
            DepartureTime = _viewModel.DepartureDate.Add(_viewModel.DepartureTime),
            PricePerPerson = decimal.Parse(_viewModel.Price),
            AvailableSeats = int.Parse(_viewModel.AvailableSeats),
            Status = "To be matched"
        };

        await _dbService.SaveTripAsync(trip);
        await DisplayAlert("Success", "the itinerary has been published", "OK");
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "campus_carpool.db3");
        await DisplayAlert("数据库路径", dbPath, "OK");
        await Shell.Current.GoToAsync(".."); 
    }

    private async void GoMain(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
}