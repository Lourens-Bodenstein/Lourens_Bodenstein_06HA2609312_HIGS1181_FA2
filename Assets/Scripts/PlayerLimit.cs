using UnityEngine;

public class PlayerLimit : MonoBehaviour
{
    void Update()
    {
        // Define your boundaries based on the 12x12 grid (half-width/height)
        float minX = -5.5f;
        float maxX = 5.5f;
        float minY = -5.5f;
        float maxY = 5.5f;

        // Get current position
        Vector3 currentPos = transform.position;

        // Clamp the position so it never exceeds the boundaries
        currentPos.x = Mathf.Clamp(currentPos.x, minX, maxX);
        currentPos.y = Mathf.Clamp(currentPos.y, minY, maxY);

        // Apply the clamped position back to the player
        transform.position = currentPos;
    }
}
