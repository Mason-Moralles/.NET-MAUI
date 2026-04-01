namespace TaskManager.Services;

/// <summary>
/// Кроссплатформенная реализация ILocationService через MAUI Geolocation.Default.
/// На Android требует разрешения ACCESS_FINE_LOCATION / ACCESS_COARSE_LOCATION.
/// На Windows использует встроенную геолокацию (может потребовать разрешение).
/// </summary>
public class LocationService : ILocationService
{
    public async Task<LocationData?> GetCurrentLocationAsync()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                return null;

            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location == null) return null;

            var displayName = $"{location.Latitude:F4}°, {location.Longitude:F4}°";

            return new LocationData(location.Latitude, location.Longitude, displayName);
        }
        catch (FeatureNotSupportedException)
        {
            // Геолокация не поддерживается на устройстве
            return null;
        }
        catch (FeatureNotEnabledException)
        {
            // GPS отключён
            return null;
        }
        catch (PermissionException)
        {
            return null;
        }
        catch
        {
            return null;
        }
    }
}
