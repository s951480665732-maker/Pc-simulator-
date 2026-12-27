using UnityEngine;

/// <summary>One-time hidden collectible. Give it a unique save ID and place it in a hard-to-find spot.</summary>
[RequireComponent(typeof(Collider))]
public class HiddenCollectible : MonoBehaviour
{
    [SerializeField] private string collectibleId = "secret_01";
    [SerializeField] private int creditsReward = 250;
    [SerializeField] private bool hideAfterCollected = true;
    private void Reset() { GetComponent<Collider>().isTrigger = true; }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() == null && other.GetComponentInParent<ExpansionDemoController>() == null) return;
        string key = "PCSim_Secret_" + collectibleId;
        if (PlayerPrefs.GetInt(key, 0) == 1) { if (hideAfterCollected) gameObject.SetActive(false); return; }
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        CreditsWallet wallet = FindObjectOfType<CreditsWallet>();
        if (wallet != null) wallet.Add(creditsReward);
        if (hideAfterCollected) gameObject.SetActive(false);
    }
}
