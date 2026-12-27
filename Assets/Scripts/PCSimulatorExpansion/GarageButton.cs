using UnityEngine;
using UnityEngine.Events;

/// <summary>Connect a UI Button OnClick to Press, or call it from an in-world button.</summary>
public class GarageButton : MonoBehaviour
{
    [SerializeField] private GarageDoorController target;
    [SerializeField] private bool toggle = true;
    [SerializeField] private UnityEvent onPressed;
    public void Press()
    {
        if (target != null)
        {
            if (toggle) target.Toggle();
            else target.Open();
        }
        if (onPressed != null) onPressed.Invoke();
    }
    public void CloseGarage() { if (target != null) target.Close(); }
}
