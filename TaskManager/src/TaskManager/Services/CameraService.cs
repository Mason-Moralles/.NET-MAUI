namespace TaskManager.Services;

/// <summary>
/// Кроссплатформенная реализация ICameraService через MAUI MediaPicker.Default.
/// На Android требует разрешение CAMERA + READ_MEDIA_IMAGES.
/// На Windows использует выбор файла (камера недоступна на десктопе).
/// </summary>
public class CameraService : ICameraService
{
    public bool IsCameraAvailable => MediaPicker.Default.IsCaptureSupported;

    public async Task<string?> CapturePhotoAsync()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
                return null;

            var photo = await MediaPicker.Default.CapturePhotoAsync(
                new MediaPickerOptions { Title = "Сфотографировать" });

            return await SaveToLocalAsync(photo);
        }
        catch
        {
            return null;
        }
    }

    public async Task<string?> PickPhotoAsync()
    {
        try
        {
            var results = await MediaPicker.Default.PickPhotosAsync(
                new MediaPickerOptions { Title = "Выбрать из галереи" });
            var photo = results?.FirstOrDefault();

            return await SaveToLocalAsync(photo);
        }
        catch
        {
            return null;
        }
    }

    private static async Task<string?> SaveToLocalAsync(FileResult? photo)
    {
        if (photo == null) return null;

        var fileName = $"task_photo_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(photo.FileName)}";
        var localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        using var stream = await photo.OpenReadAsync();
        using var fileStream = File.Create(localPath);
        await stream.CopyToAsync(fileStream);

        return localPath;
    }
}
