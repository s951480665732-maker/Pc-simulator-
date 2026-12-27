using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays a real device webcam feed in a RawImage when platform permissions allow it.</summary>
public class PhysicalCameraFeed : MonoBehaviour
{
    [SerializeField] private RawImage output;
    [SerializeField] private DevicePermissionBridge permissions;
    private WebCamTexture webcam;
    public void StartCamera()
    {
        if (permissions != null) permissions.RequestCameraPermission(StartAfterPermission);
        else StartAfterPermission(true);
    }
    private void StartAfterPermission(bool granted)
    {
        if (!granted || WebCamTexture.devices.Length == 0) return;
        StopCamera();
        webcam = new WebCamTexture();
        if (output != null) output.texture = webcam;
        webcam.Play();
    }
    public void StopCamera()
    {
        if (webcam != null)
        {
            if (webcam.isPlaying) webcam.Stop();
            Destroy(webcam);
            webcam = null;
        }
    }
    private void OnDisable() { StopCamera(); }
}
