using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleDetector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            PlayerMovement player = GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.Die();
            }
        }
    }
}