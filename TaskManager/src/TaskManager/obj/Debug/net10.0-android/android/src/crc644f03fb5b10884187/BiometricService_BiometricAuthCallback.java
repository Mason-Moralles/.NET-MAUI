package crc644f03fb5b10884187;


public class BiometricService_BiometricAuthCallback
	extends android.hardware.biometrics.BiometricPrompt.AuthenticationCallback
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onAuthenticationSucceeded:(Landroid/hardware/biometrics/BiometricPrompt$AuthenticationResult;)V:GetOnAuthenticationSucceeded_Landroid_hardware_biometrics_BiometricPrompt_AuthenticationResult_Handler\n" +
			"n_onAuthenticationFailed:()V:GetOnAuthenticationFailedHandler\n" +
			"";
		mono.android.Runtime.register ("TaskManager.Platforms.Android.Services.BiometricService+BiometricAuthCallback, TaskManager", BiometricService_BiometricAuthCallback.class, __md_methods);
	}

	public BiometricService_BiometricAuthCallback ()
	{
		super ();
		if (getClass () == BiometricService_BiometricAuthCallback.class) {
			mono.android.TypeManager.Activate ("TaskManager.Platforms.Android.Services.BiometricService+BiometricAuthCallback, TaskManager", "", this, new java.lang.Object[] {  });
		}
	}

	public void onAuthenticationSucceeded (android.hardware.biometrics.BiometricPrompt.AuthenticationResult p0)
	{
		n_onAuthenticationSucceeded (p0);
	}

	private native void n_onAuthenticationSucceeded (android.hardware.biometrics.BiometricPrompt.AuthenticationResult p0);

	public void onAuthenticationFailed ()
	{
		n_onAuthenticationFailed ();
	}

	private native void n_onAuthenticationFailed ();

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
