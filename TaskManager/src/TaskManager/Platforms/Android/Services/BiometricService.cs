using global::Android.Content;
using global::Android.Hardware.Biometrics;
using Microsoft.Maui.ApplicationModel;
using TaskManager.Services;

namespace TaskManager.Platforms.Android.Services;

/// <summary>
/// Android-реализация IBiometricService через нативный API Android.Hardware.Biometrics.
/// BiometricManager — API 29+, BiometricPrompt — API 28+.
/// На устройствах ниже API 28 возвращает false (недоступно).
/// </summary>
public class BiometricService : IBiometricService
{
    public bool IsAvailable
    {
        get
        {
            try
            {
                // BiometricManager доступен с Android 10 (API 29)
                if (!OperatingSystem.IsAndroidVersionAtLeast(29)) return false;

                var manager = global::Android.App.Application.Context.GetSystemService(
                    global::Android.Content.Context.BiometricService) as BiometricManager;

                if (manager == null) return false;

#pragma warning disable CA1422 // CanAuthenticate() deprecated in API 30, but parameterless version works fine
                return manager.CanAuthenticate() == 0;
#pragma warning restore CA1422
            }
            catch { return false; }
        }
    }

    public Task<bool> AuthenticateAsync(string reason)
    {
        var tcs = new TaskCompletionSource<bool>();

        // BiometricPrompt.Builder доступен с Android 9 (API 28)
        if (!OperatingSystem.IsAndroidVersionAtLeast(28))
        {
            tcs.SetResult(false);
            return tcs.Task;
        }

        try
        {
            var activity = Platform.CurrentActivity;
            if (activity == null)
            {
                tcs.SetResult(false);
                return tcs.Task;
            }

            var executor = activity.MainExecutor!;
            var cancelListener = new CancelClickListener(tcs);

            var prompt = new BiometricPrompt.Builder(activity)
                .SetTitle("Биометрическая аутентификация")
                .SetSubtitle(reason)
                .SetNegativeButton("Отмена", executor, cancelListener)
                .Build();

            prompt.Authenticate(new global::Android.OS.CancellationSignal(), executor,
                new BiometricAuthCallback(tcs));
        }
        catch
        {
            tcs.TrySetResult(false);
        }

        return tcs.Task;
    }

    private sealed class CancelClickListener
        : Java.Lang.Object, global::Android.Content.IDialogInterfaceOnClickListener
    {
        private readonly TaskCompletionSource<bool> _tcs;
        public CancelClickListener(TaskCompletionSource<bool> tcs) => _tcs = tcs;
        public void OnClick(global::Android.Content.IDialogInterface? dialog, int which)
            => _tcs.TrySetResult(false);
    }

    private sealed class BiometricAuthCallback : BiometricPrompt.AuthenticationCallback
    {
        private readonly TaskCompletionSource<bool> _tcs;
        public BiometricAuthCallback(TaskCompletionSource<bool> tcs) => _tcs = tcs;

        public override void OnAuthenticationSucceeded(BiometricPrompt.AuthenticationResult? result)
            => _tcs.TrySetResult(true);
        public override void OnAuthenticationFailed()
            => _tcs.TrySetResult(false);
    }
}
