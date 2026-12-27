using UnityEngine;
using UnityEngine.Events;

/// <summary>Optional basic gamepad actions. Wire UnityEvents to existing movement/interact methods.</summary>
public class GamepadInputBridge : MonoBehaviour
{
    [SerializeField] private UnityEvent onInteract;
    [SerializeField] private UnityEvent onJump;
    [SerializeField] private UnityEvent onMenu;
    private void Update()
    {
        if (Input.GetButtonDown("Submit")) onInteract?.Invoke();
        if (Input.GetButtonDown("Jump")) onJump?.Invoke();
        if (Input.GetKeyDown(KeyCode.JoystickButton7)) onMenu?.Invoke();
    }
}
