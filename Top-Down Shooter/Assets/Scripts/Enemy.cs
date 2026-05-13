using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Check if the thing that bumped into us is the Player
        if (collision.CompareTag("Player"))
        {
            Debug.Log("<color=red>Player Destroyed!</color>");
            // 2. Destroy the player
            Destroy(collision.gameObject);

            // 3. Restart the level so the player can try again
            RestartLevel();
        }
    }

    void RestartLevel()
    {
        // This reloads the current scene after a tiny delay or instantly
        Debug.Log("<color=yellow>Game Resetting...</color>");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
