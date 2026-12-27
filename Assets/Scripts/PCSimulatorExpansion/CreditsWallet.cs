using UnityEngine;
using UnityEngine.UI;

/// <summary>Separate optional currency balance; does not overwrite the original Bitcoin save.</summary>
public class CreditsWallet : MonoBehaviour
{
    private const string SaveKey = "PCSim_Credits";
    [SerializeField] private Text balanceLabel;
    [SerializeField] private int startingCredits = 2000;
    public int Balance { get; private set; }
    private void Awake()
    {
        Balance = PlayerPrefs.GetInt(SaveKey, startingCredits);
        Refresh();
    }
    public bool TrySpend(int amount)
    {
        if (amount < 0 || Balance < amount) return false;
        Balance -= amount; Save(); return true;
    }
    public void Add(int amount)
    {
        if (amount <= 0) return;
        Balance = Mathf.Min(int.MaxValue, Balance + amount); Save();
    }
    public void ExchangeBitcoin(float bitcoinAmount, float creditsPerBitcoin)
    {
        if (bitcoinAmount <= 0f || creditsPerBitcoin <= 0f) return;
        float current = PlayerPrefs.GetFloat("Bitcoin", 0f);
        if (current < bitcoinAmount) return;
        int gained = Mathf.FloorToInt(bitcoinAmount * creditsPerBitcoin);
        if (gained <= 0) return;
        PlayerPrefs.SetFloat("Bitcoin", current - bitcoinAmount);
        Add(gained);
    }
    private void Save() { PlayerPrefs.SetInt(SaveKey, Balance); PlayerPrefs.Save(); Refresh(); }
    private void Refresh() { if (balanceLabel != null) balanceLabel.text = Balance.ToString("N0"); }
}
