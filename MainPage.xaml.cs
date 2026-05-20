using CampusCarPool.Services;
using CampusCarPool.ViewModels;

namespace CampusCarPool;

public partial class MainPage : ContentPage
{
    private readonly ILocationService _locationService;
    private readonly MainPageViewModel _viewModel;

    public MainPage(ILocationService locationService)
    {
        InitializeComponent();
        _locationService = locationService;
        _viewModel = new MainPageViewModel();
        BindingContext = _viewModel;
    }

    private async void GoPublish(object sender, EventArgs e)
    {
        
        await Shell.Current.GoToAsync(nameof(PublishPage));
    }

    private async void OnGetLocationClicked(object sender, EventArgs e)
    {
        var location = await _locationService.GetCurrentLocationAsync();
        if (location != null)
        {
            
            await DisplayAlert("Current position", $"latitude：{location.Latitude}\nlongitude：{location.Longitude}", "ok");
        }
        else
        {
            await DisplayAlert("Prompt", "unable to get the location，please check the permissions and GPS。", "OK");
        }
    }
}