using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Tooltip("Degrees per second for X, Y, and Z axes")]
    public Vector3 rotationSpeed = new Vector3(0f, 100f, 0f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
