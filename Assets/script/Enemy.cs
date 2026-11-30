using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public GameManager gameManager;

    private bool isDead = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Damage"))
        {
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Damage"))
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("PlayerDeath: GameManager जोडिएको छैन!");
            return;
        }

        isDead = true;
        gameManager.GameOver();
    }
}