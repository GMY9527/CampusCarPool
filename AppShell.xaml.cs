namespace CampusCarPool;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute(nameof(PublishPage), typeof(PublishPage));
        Routing.RegisterRoute(nameof(MyTripsPage), typeof(MyTripsPage));
    }
}
