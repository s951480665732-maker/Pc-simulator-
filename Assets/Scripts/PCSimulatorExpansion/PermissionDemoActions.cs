using UnityEngine;
using UnityEngine.UI;

/// <summary>UI-friendly wrappers for microphone and webcam permission prompts.</summary>
public class PermissionDemoActions : MonoBehaviour
{
    [SerializeField] private DevicePermissionBridge permissions;
    [SerializeField] private Text status;
    public void AskForMicrophone()
    {
        if (permissions == null) return;
        permissions.RequestMicrophonePermission(ok => SetStatus(ok ? "Microphone permission granted" : "Microphone permission not granted"));
    }
    public void AskForCamera()
    {
        if (permissions == null) return;
        permissions.RequestCameraPermission(ok => SetStatus(ok ? "Camera permission granted" : "Camera permission not granted"));
    }
    private void SetStatus(string value) { if (status != null) status.text = value; }
}
