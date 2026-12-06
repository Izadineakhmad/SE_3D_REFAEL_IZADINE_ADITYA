using UnityEngine;

public class CoinDetector : MonoBehaviour
{
    public int scoreValue = 10;
    public AudioClip impactSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (impactSound != null)
            AudioSource.PlayClipAtPoint(impactSound, transform.position);

        FindFirstObjectByType<GameUIManager>()?.AddScore(scoreValue);
        Destroy(gameObject);
    }
}