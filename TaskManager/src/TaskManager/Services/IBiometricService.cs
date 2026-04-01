namespace TaskManager.Services;

/// <summary>
/// Сервис биометрической аутентификации.
/// Android: BiometricPrompt (AndroidX.Biometric).
/// Windows: UserConsentVerifier (Windows Hello).
/// </summary>
public interface IBiometricService
{
    /// <summary>Поддерживает ли устройство биометрическую аутентификацию.</summary>
    bool IsAvailable { get; }

    /// <summary>
    /// Запросить биометрическую аутентификацию.
    /// Возвращает true при успехе, false при отказе или ошибке.
    /// </summary>
    Task<bool> AuthenticateAsync(string reason);
}
