namespace TaskManager.Services;

/// <summary>
/// Кроссплатформенный сервис для получения геолокации.
/// Реализация: Services/LocationService.cs через Geolocation.Default.
/// </summary>
public interface ILocationService
{
    /// <summary>
    /// Получить текущее местоположение устройства.
    /// Возвращает null если разрешение не получено или геолокация недоступна.
    /// </summary>
    Task<LocationData?> GetCurrentLocationAsync();
}

/// <summary>Данные о местоположении.</summary>
public record LocationData(double Latitude, double Longitude, string DisplayName);
