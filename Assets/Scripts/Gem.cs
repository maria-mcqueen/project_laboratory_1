using UnityEngine;

public class Gem : CollectibleBase
{
    [SerializeField] private GemColor color;

    protected override void OnCollected()
    {
        SwordUpgrade.AddGem(color);
        AudioManager.Instance.PlayCoin(); // temporar, același sunet ca moneda
    }
    protected override bool CanCollect(Collider2D player)
    {
        PlayerAttack attack = player.GetComponent<PlayerAttack>();
        return attack != null && attack.HasSword;
    }
}
