using UnityEngine;

public static class Vibration
{
    public static event System.Action<long, long> OnVibrate;
    public static bool Enabled = true;

#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject _vibrator;
    static AndroidJavaClass _effectClass;
    static int _sdk;

    static AndroidJavaObject Vibrator
    {
        get
        {
            if (_vibrator == null)
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                using var version = new AndroidJavaClass("android.os.Build$VERSION");
                _sdk = version.GetStatic<int>("SDK_INT");
                if (_sdk >= 26) _effectClass = new AndroidJavaClass("android.os.VibrationEffect");
            }
            return _vibrator;
        }
    }
#endif

    /// <summary>세기 조절이 실제로 되는 기기인지</summary>
    public static bool CanControlAmplitude
    {
        get
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return Vibrator != null && _sdk >= 26 && Vibrator.Call<bool>("hasAmplitudeControl");
#else
            return false;
#endif
        }
    }

    /// <param name="ms">진동 시간(밀리초)</param>
    /// <param name="amplitude">세기 1~255, -1 = 기기 기본</param>
    public static void Vibrate(long ms, int amplitude = -1)
    {
        OnVibrate?.Invoke(ms, ms);
        if (!Enabled) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        Debug.Log($"[Vibration] Vibrate called ms={ms} amp={amplitude}");
        try
        {
            if (Vibrator == null)
            {
                Debug.LogWarning("[Vibration] Vibrator is null");
                return;
            }
            Debug.Log($"[Vibration] sdk={_sdk} hasVibrator={Vibrator.Call<bool>("hasVibrator")}");
            if (_sdk >= 26)
            {
                using var effect = _effectClass.CallStatic<AndroidJavaObject>("createOneShot", ms, amplitude);
                Vibrator.Call("vibrate", effect);
            }
            else
            {
                Vibrator.Call("vibrate", ms);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Vibration] {e}");
        }
#else
        Handheld.Vibrate();
#endif
    }

    /// <param name="pattern">웹 navigator.vibrate와 같은 순서: [울림, 쉼, 울림, ...] (밀리초)</param>
    public static void VibratePattern(long[] pattern)
    {
        long on = 0, total = 0;
        for (int i = 0; i < pattern.Length; i++)
        {
            total += pattern[i];
            if (i % 2 == 0) on += pattern[i];
        }
        OnVibrate?.Invoke(on, total);
        if (!Enabled) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            if (Vibrator == null) return;
            // 안드로이드는 [쉼, 울림, 쉼, ...] 순서라 맨 앞에 0을 붙임
            var timings = new long[pattern.Length + 1];
            pattern.CopyTo(timings, 1);
            if (_sdk >= 26)
            {
                using var effect = _effectClass.CallStatic<AndroidJavaObject>("createWaveform", timings, -1);
                Vibrator.Call("vibrate", effect);
            }
            else
            {
                Vibrator.Call("vibrate", timings, -1);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Vibration] {e}");
        }
#else
        Handheld.Vibrate();
#endif
    }

    public static void Cancel()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Vibrator?.Call("cancel");
#endif
    }
}