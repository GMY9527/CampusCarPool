using System.Diagnostics;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel;

namespace CampusCarPool.Services
{
    public class LocationService : ILocationService
    {
        public async Task<Location> GetCurrentLocationAsync()
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                    return null;

                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                var location = await Geolocation.Default.GetLocationAsync(request);
                return location;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GPS error: {ex.Message}");
                return null;
            }
        }

        public async Task<string> GetCurrentAddressAsync()
        {
            var location = await GetCurrentLocationAsync();
            if (location == null) return "Unknown location";

            var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
            var placemark = placemarks.FirstOrDefault();
            if (placemark != null)
                return $"{placemark.Thoroughfare} {placemark.Locality}".Trim();

            return $"{location.Latitude:F4},{location.Longitude:F4}";
        }
    }
}