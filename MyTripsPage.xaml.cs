using CampusCarPool.Services;
using CampusCarPool.ViewModels;

namespace CampusCarPool;

public partial class MyTripsPage : ContentPage
{
    private readonly MyTripsPageViewModel _viewModel;

    public MyTripsPage()
    {
        InitializeComponent();
        var dbService = MauiProgram.ServiceProvider!.GetRequiredService<IDatabaseService>();
        _viewModel = new MyTripsPageViewModel(dbService);
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadMyTrips();
    }
}