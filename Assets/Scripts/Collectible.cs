using UnityEngine;

public class Collectible : CollectibleBase
{
    [SerializeField] private int scoreValue = 1;

    protected override void OnCollected()
    {
        GameManager.Instance.AddScore(scoreValue);
        AudioManager.Instance.PlayCoin();
    }
}