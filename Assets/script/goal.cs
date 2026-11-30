using System.Collections;
using UnityEngine;

public class goal : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject coinEffectPrefab;
    public Transform coinSpawnPoint;

    public SpriteRenderer chestRenderer;
    public Sprite[] openFrames;
    public float frameTime = 0.12f;

    public int coinAmount = 30;
    public float spawnInterval = 0.05f;

    private bool hasWon = false;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (chestRenderer != null &&
            openFrames != null &&
            openFrames.Length > 0)
        {
            chestRenderer.sprite = openFrames[0];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasWon)
        {
            return;
        }

        player movement =
            other.GetComponentInParent<player>();

        if (movement == null)
        {
            return;
        }

        hasWon = true;
        movement.enabled = false;

        Rigidbody2D playerBody =
            movement.GetComponent<Rigidbody2D>();

        if (playerBody != null)
        {
            playerBody.linearVelocity = Vector2.zero;
            playerBody.simulated = false;
        }

        StartCoroutine(OpenChest());
    }

    private IEnumerator OpenChest()
    {
        // Show the chest pictures in order.
        if (chestRenderer != null && openFrames != null)
        {
            foreach (Sprite frame in openFrames)
            {
                if (frame != null)
                {
                    chestRenderer.sprite = frame;
                    yield return new WaitForSeconds(frameTime);
                }
            }
        }

        // Release coins after the chest opens.
        if (coinEffectPrefab != null && coinSpawnPoint != null)
        {
            for (int i = 0; i < coinAmount; i++)
            {
                GameObject newCoin = Instantiate(
                    coinEffectPrefab,
                    coinSpawnPoint.position,
                    Quaternion.identity
                );

                Rigidbody2D coinBody =
                    newCoin.GetComponent<Rigidbody2D>();

                if (coinBody != null)
                {
                    coinBody.linearVelocity = new Vector2(
                        Random.Range(-4f, 4f),
                        Random.Range(6f, 10f)
                    );

                    coinBody.angularVelocity =
                        Random.Range(-250f, 250f);
                }

                Destroy(newCoin, 4f);

                yield return new WaitForSeconds(spawnInterval);
            }
        }

        yield return new WaitForSeconds(0.5f);

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }
}