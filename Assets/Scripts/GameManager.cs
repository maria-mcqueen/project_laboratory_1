using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;
    private Vector3 respawnPosition;
    private List<GameObject> removedSinceCheckpoint = new List<GameObject>();
    private int checkpointScore;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject deathScreenPanel;
    [SerializeField] private Transform respawnPoint;

    private GameObject player;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        deathScreenPanel.SetActive(false);
        respawnPosition = respawnPoint.position;
        SwordUpgrade.SaveCheckpoint();
        checkpointScore = score;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Scor: " + score;
    }

    public void PlayerDied()
    {
        deathScreenPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        respawnPosition = newPosition;
        checkpointScore = score;           // scorul de până aici rămâne
        SwordUpgrade.SaveCheckpoint();
        removedSinceCheckpoint.Clear();    // ce am luat până aici rămâne luat
    }

    public void RemoveObject(GameObject obj)
    {
        obj.SetActive(false);
        removedSinceCheckpoint.Add(obj);
    }

    public void Respawn()
    {
        Time.timeScale = 1f;
        deathScreenPanel.SetActive(false);

        foreach (GameObject obj in removedSinceCheckpoint)
        {
            obj.SetActive(true);
        }
        removedSinceCheckpoint.Clear();
        score = checkpointScore;
        SwordUpgrade.RestoreCheckpoint();
        scoreText.text = "Scor: " + score;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        player.transform.position = respawnPosition;

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        health.ResetHealth();
    }
}