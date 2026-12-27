using UnityEngine;

/// <summary>Place on a generator trigger. Laptops with LaptopBattery charge while inside.</summary>
[RequireComponent(typeof(Collider))]
public class GeneratorLaptopCharger : MonoBehaviour
{
    [SerializeField] private bool generatorEnabled = true;
    private void Reset() { GetComponent<Collider>().isTrigger = true; }
    public void SetGeneratorEnabled(bool value) { generatorEnabled = value; }
    private void OnTriggerStay(Collider other)
    {
        if (!generatorEnabled) return;
        LaptopBattery battery = other.GetComponentInParent<LaptopBattery>();
        if (battery != null) battery.SetCharging(true);
    }
    private void OnTriggerExit(Collider other)
    {
        LaptopBattery battery = other.GetComponentInParent<LaptopBattery>();
        if (battery != null) battery.SetCharging(false);
    }
}
