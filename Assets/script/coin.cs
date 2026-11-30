
using UnityEngine;

public class coin : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
        {
            return;
        }

        CoinCollector collector =
            other.GetComponentInParent<CoinCollector>();

        if (collector == null)
        {
            return;
        }

        collected = true;

        collector.AddCoin();

        Destroy(gameObject);
    }
}