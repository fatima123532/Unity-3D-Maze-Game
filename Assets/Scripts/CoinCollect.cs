using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    public int coinValue = 1;
    public float rotateSpeed = 100f;

    // Drag PlayerArmature here in Inspector
    public PlayerHealth playerHealth;

    void Update()
    {
        // Spin the coin slowly
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if Player touched the coin
        if (other.gameObject.tag == "Player")
        {
            if (playerHealth == null)
            {
                playerHealth = other.GetComponent<PlayerHealth>();
            }

            if (playerHealth != null)
            {
                playerHealth.coins = playerHealth.coins + coinValue;
                Debug.Log("Coin Collected! Total Coins: " + playerHealth.coins);
            }

            // Hide the coin after collecting
            gameObject.SetActive(false);
        }
    }
}
