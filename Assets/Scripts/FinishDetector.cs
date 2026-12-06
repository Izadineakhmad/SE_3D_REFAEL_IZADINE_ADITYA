using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishDetector : MonoBehaviour
{
    [Header("Referensi")]
    public GameUIManager uiManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (uiManager != null)
        {
            uiManager.TriggerWin();
        }
        else
        {
            Debug.LogWarning("GameUIManager belum di-assign di Inspector pada objek " + gameObject.name);
        }
    }
}