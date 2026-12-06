using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Tooltip("Derajat per detik sesuai dengan X, Y, dan Z")]
    public Vector3 rotationSpeed = new Vector3(0f, 100f, 0f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
