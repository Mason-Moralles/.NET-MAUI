using Windows.Security.Credentials.UI;
using TaskManager.Services;

namespace TaskManager.Platforms.Windows.Services;

/// <summary>
/// Windows-реализация IBiometricService через Windows Hello (UserConsentVerifier).
/// Поддерживает PIN, лицо, отпечаток пальца в зависимости от настроек устройства.
/// </summary>
public class BiometricService : IBiometricService
{
    public bool IsAvailable
    {
        get
        {
            try
            {
                // Проверяем доступность синхронно через GetAwaiter для свойства
                var availability = UserConsentVerifier
                    .CheckAvailabilityAsync()
                    .AsTask()
                    .GetAwaiter()
                    .GetResult();
                return availability == UserConsentVerifierAvailability.Available;
            }
            catch { return false; }
        }
    }

    public async Task<bool> AuthenticateAsync(string reason)
    {
        try
        {
            var result = await UserConsentVerifier.RequestVerificationAsync(reason);
            return result == UserConsentVerificationResult.Verified;
        }
        catch { return false; }
    }
}
