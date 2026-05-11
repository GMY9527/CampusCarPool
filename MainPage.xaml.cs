namespace CampusCarPool;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
    private async void GoPublish(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(PublishPage));
    }
}