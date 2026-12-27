using UnityEngine;
using UnityEngine.UI;

/// <summary>Simple rechargeable battery component for a laptop/device.</summary>
public class LaptopBattery : MonoBehaviour
{
    [SerializeField, Range(0f, 100f)] private float charge = 100f;
    [SerializeField] private float drainPerSecond = 0.12f;
    [SerializeField] private float chargePerSecond = 4f;
    [SerializeField] private Text chargeLabel;
    private bool poweredOn = true;
    private bool charging;
    public float Charge => charge;
    public bool IsCharging => charging;
    private void Update()
    {
        if (poweredOn && !charging) charge = Mathf.Max(0f, charge - drainPerSecond * Time.deltaTime);
        if (charging) charge = Mathf.Min(100f, charge + chargePerSecond * Time.deltaTime);
        if (chargeLabel != null) chargeLabel.text = Mathf.RoundToInt(charge) + "%" + (charging ? " ⚡" : "");
    }
    public void SetPowered(bool value) { poweredOn = value; }
    public void SetCharging(bool value) { charging = value; }
    public void ChargeFromGenerator(float amount) { charge = Mathf.Clamp(charge + amount, 0f, 100f); }
}
