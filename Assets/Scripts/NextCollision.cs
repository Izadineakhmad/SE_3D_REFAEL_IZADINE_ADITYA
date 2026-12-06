using UnityEngine;
using UnityEngine.SceneManagement;

public class NextCollision : MonoBehaviour
{
    public string NextScene = "GameplayScene1";
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(NextScene);
    }
}