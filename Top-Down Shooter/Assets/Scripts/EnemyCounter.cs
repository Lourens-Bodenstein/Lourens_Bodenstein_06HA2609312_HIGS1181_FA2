using UnityEngine;
using TMPro;

public class EnemyCounter : MonoBehaviour
{
    public TMP_Text enemyText;

    void Update()
    {
        // Find all active GameObjects with the "Enemy" tag
        int count = GameObject.FindGameObjectsWithTag("Enemy").Length;

        // Update the UI text
        enemyText.text = "Enemies Left: " + count.ToString();
    }
}
