using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotationSpeed = 100f; // Kasi ya kuzunguka

    void Update()
    {
        // Zungusha sarafu
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    // OnTriggerEnter inaitwa wakati collider (Is Trigger=true) inapoingia kwenye collider nyingine
    void OnTriggerEnter(Collider other)
    {
        // Cheki kama kilichogonga kina tag ya "Player"
        if (other.CompareTag("Player"))
        {
            // Pata PlayerController script kutoka kwa mchezaji
            PlayerController playerController = other.GetComponent<PlayerController>();

            // Kama PlayerController inapatikana, ongeza sarafu
            if (playerController != null)
            {
                playerController.CollectCoin(); // Ita CollectCoin method kwenye PlayerController
            }

            // Futa sarafu baada ya kukusanywa
            Destroy(gameObject);
        }
    }
}