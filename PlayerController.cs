using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Player Stats")]
    public int playerLives = 3;
    public int currentCoins = 0;

    [Header("UI References")]
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI coinsText;

    [Header("Movement Settings")]
    public float moveSpeed = 8f;         // kasi ya kwenda mbele
    public float laneOffset = 4f;        // umbali kati ya lanes
    public float laneChangeSpeed = 10f;  // speed ya kubadilisha lanes
    public float jumpForce = 7f;

    private int desiredLane = 0; // -1 kushoto, 0 kati, 1 kulia
    private bool isGrounded = true;

    [Header("Damage Cooldown")]
    private bool isInvincible = false;
    public float invincibleDuration = 1.0f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public int bulletCost = 2;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody missing on Player GameObject!");
            enabled = false;
            return;
        }

        UpdateLivesDisplay();
        UpdateCoinsDisplay();
    }

    private void Update()
    {
        if (playerLives <= 0)
            return;

        // Lane Switching
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (desiredLane > -1)
                desiredLane--;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (desiredLane < 1)
                desiredLane++;
        }

        // Jump
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        // Shooting
        if (Input.GetKeyDown(KeyCode.Mouse0) || Input.GetKeyDown(KeyCode.J))
        {
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        if (playerLives <= 0) return;

        // Kusukuma player mbele kila wakati
        Vector3 forwardMove = Vector3.forward * moveSpeed * Time.fixedDeltaTime;

        // Position ya lane iliyochaguliwa
        float targetX = desiredLane * laneOffset;
        float newX = Mathf.Lerp(transform.position.x, targetX, Time.fixedDeltaTime * laneChangeSpeed);

        Vector3 targetPosition = new Vector3(newX, transform.position.y, transform.position.z) + forwardMove;
        rb.MovePosition(targetPosition);
    }

    // Collision na ardhi ili kuruhusu kuruka tena
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Obstacle") && !isInvincible)
        {
            playerLives--;
            UpdateLivesDisplay();
            Destroy(collision.gameObject);

            if (playerLives <= 0)
            {
                GameOver();
            }
            else
            {
                StartCoroutine(InvincibilityCooldown());
            }
        }
        if (collision.gameObject.CompareTag("JumpObstacle") && !isInvincible)
        {
            playerLives--;
            UpdateLivesDisplay();
            Destroy(collision.gameObject);

            if (playerLives <= 0)
            {
                GameOver();
            }
            else
            {
                StartCoroutine(InvincibilityCooldown());
            }
        }
    }

    private System.Collections.IEnumerator InvincibilityCooldown()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleDuration);
        isInvincible = false;
    }

    public void CollectCoin()
    {
        currentCoins++;
        UpdateCoinsDisplay();
    }

    void Shoot()
    {
        if (bulletPrefab == null || bulletSpawnPoint == null) return;

        if (currentCoins >= bulletCost)
        {
            currentCoins -= bulletCost;
            UpdateCoinsDisplay();

            Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        }
    }

    void UpdateLivesDisplay()
    {
        if (livesText != null)
            livesText.text = "Lives: " + playerLives;
    }

    void UpdateCoinsDisplay()
    {
        if (coinsText != null)
            coinsText.text = "Coins: " + currentCoins;
    }

    void GameOver()
    {
        moveSpeed = 0f;
        Debug.Log("GAME OVER!");
        // SceneManager.LoadScene("GameOverScene");
    }
}
