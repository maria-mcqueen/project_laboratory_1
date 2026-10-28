using UnityEngine;

public class SwordPickup : CollectibleBase
{
    private bool collected;

    protected override void OnCollected()
    {
        PlayerAttack player = FindFirstObjectByType<PlayerAttack>();
        if (player != null) player.SetSword(true);
        AudioManager.Instance.PlayCoin(); // temporar, același sunet ca la monedă
        collected = true;
    }

    void OnEnable()
    {
        // Dacă reapare la respawn (ai murit înainte de următorul checkpoint),
        // jucătorul pierde sabia și trebuie s-o ia din nou, ca la monede.
        if (collected)
        {
            collected = false;
            PlayerAttack player = FindFirstObjectByType<PlayerAttack>();
            if (player != null) player.SetSword(false);
        }
    }
}