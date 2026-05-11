namespace CampusCarPool;

public partial class PublishPage : ContentPage
{
    public PublishPage()
    {
        InitializeComponent();
    }
    private async void GoMain(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}