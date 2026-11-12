using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Level2"; // numele scenei, exact ca în Project

    private bool loading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (loading || !other.CompareTag("Player")) return;
        loading = true;               // ca să nu încarce de două ori
        Time.timeScale = 1f;          // siguranță: timpul să nu rămână oprit
        SceneManager.LoadScene(nextSceneName);
    }
}
