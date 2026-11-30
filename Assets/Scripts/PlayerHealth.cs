using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // Health settings (visible in Inspector)
    public int maxLives = 3;
    public int currentLives = 3;

    // Coin counter (visible in Inspector)
    public int coins = 0;

    // Drag the Start pad here in Inspector
    public Transform startPoint;

    // Time before player can get hit again (prevents losing all lives in 1 touch)
    public float hitCooldown = 1.5f;
    private float cooldownTimer = 0f;

    private CharacterController controller;

    void Start()
    {
        // Set starting lives
        currentLives = maxLives;

        // Get CharacterController on this player
        controller = GetComponent<CharacterController>();

        Debug.Log("Game Started! Lives: " + currentLives + " | Coins: " + coins);
    }

    void Update()
    {
        // Count down cooldown timer
        if (cooldownTimer > 0f)
        {
            cooldownTimer = cooldownTimer - Time.deltaTime;
        }
    }

    // Runs when CharacterController hits a collider
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Check if we hit an Obstacle
        if (hit.gameObject.tag == "Obstacle")
        {
            // Only take damage if cooldown is finished
            if (cooldownTimer <= 0f)
            {
                currentLives = currentLives - 1;
                cooldownTimer = hitCooldown;

                Debug.Log("Hit Obstacle! Lives left: " + currentLives);

                // If all lives are zero, go back to start point
                if (currentLives <= 0)
                {
                    Debug.Log("All lives lost! Returning to Start...");
                    RespawnAtStart();
                }
            }
        }
    }

    void RespawnAtStart()
    {
        // Reset lives back to max
        currentLives = maxLives;

        if (startPoint != null)
        {
            // Turn off CharacterController briefly so position can change
            if (controller != null)
            {
                controller.enabled = false;
            }

            transform.position = startPoint.position + new Vector3(0f, 0.5f, 0f);

            if (controller != null)
            {
                controller.enabled = true;
            }
        }

        Debug.Log("Respawned at Start! Lives: " + currentLives);
    }
}
