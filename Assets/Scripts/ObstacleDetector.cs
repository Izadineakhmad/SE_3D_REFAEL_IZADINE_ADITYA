using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleDetector : MonoBehaviour
{
    [Header("Referensi")]
    public GameUIManager uiManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            PlayerMovement player = GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.Die();
            }

            if (uiManager != null)
            {
                uiManager.TriggerLose();
            }
            else
            {
                Debug.LogWarning("GameUIManager belum di-assign di Inspector pada objek " + gameObject.name);
            }
        }
    }
}