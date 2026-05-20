using Microsoft.Maui.Devices.Sensors;

namespace CampusCarPool.Services
{
    public interface ILocationService
    {
        Task<Location> GetCurrentLocationAsync();
        Task<string> GetCurrentAddressAsync();
    }
}