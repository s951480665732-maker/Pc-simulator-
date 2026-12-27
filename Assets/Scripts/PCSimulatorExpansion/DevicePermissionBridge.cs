using System;
using UnityEngine;

/// <summary>Runtime permission helpers for microphone and camera access.</summary>
public class DevicePermissionBridge : MonoBehaviour
{
    public void RequestMicrophonePermission(Action<bool> callback = null)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
        { callback?.Invoke(true); return; }
        var callbacks = new UnityEngine.Android.PermissionCallbacks();
        callbacks.PermissionGranted += _ => callback?.Invoke(true);
        callbacks.PermissionDenied += _ => callback?.Invoke(false);
        callbacks.PermissionDeniedAndDontAskAgain += _ => callback?.Invoke(false);
        UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone, callbacks);
#else
        callback?.Invoke(Application.HasUserAuthorization(UserAuthorization.Microphone));
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            StartCoroutine(RequestDesktop(UserAuthorization.Microphone, callback));
#endif
    }
    public void RequestCameraPermission(Action<bool> callback = null)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
        { callback?.Invoke(true); return; }
        var callbacks = new UnityEngine.Android.PermissionCallbacks();
        callbacks.PermissionGranted += _ => callback?.Invoke(true);
        callbacks.PermissionDenied += _ => callback?.Invoke(false);
        callbacks.PermissionDeniedAndDontAskAgain += _ => callback?.Invoke(false);
        UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera, callbacks);
#else
        StartCoroutine(RequestDesktop(UserAuthorization.WebCam, callback));
#endif
    }
    private System.Collections.IEnumerator RequestDesktop(UserAuthorization kind, Action<bool> callback)
    {
        yield return Application.RequestUserAuthorization(kind);
        callback?.Invoke(Application.HasUserAuthorization(kind));
    }
}
