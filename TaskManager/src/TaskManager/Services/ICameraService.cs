namespace TaskManager.Services;

/// <summary>
/// Кроссплатформенный сервис для работы с камерой и галереей.
/// Реализация: Services/CameraService.cs через MediaPicker.Default.
/// </summary>
public interface ICameraService
{
    /// <summary>Доступна ли камера устройства.</summary>
    bool IsCameraAvailable { get; }

    /// <summary>Сделать фото камерой. Возвращает локальный путь к файлу или null.</summary>
    Task<string?> CapturePhotoAsync();

    /// <summary>Выбрать фото из галереи. Возвращает локальный путь к файлу или null.</summary>
    Task<string?> PickPhotoAsync();
}
