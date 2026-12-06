using UnityEngine;

public enum Pilihan { X, Y, Z }

public class PingPong : MonoBehaviour
{
    public Pilihan currentState = Pilihan.X;
    public float speed = 2.0f;
    public float distance = 5.0f;

    [Tooltip("Centang untuk bergerak ke arah berlawanan (negatif)")]
    public bool reverse = false;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float direction = reverse ? -1f : 1f;
        float offset = Mathf.PingPong(Time.time * speed, distance) * direction;

        switch (currentState)
        {
            case Pilihan.X:
                transform.position = new Vector3(startPos.x + offset, transform.position.y, transform.position.z);
                break;
            case Pilihan.Y:
                transform.position = new Vector3(transform.position.x, startPos.y + offset, transform.position.z);
                break;
            case Pilihan.Z:
                transform.position = new Vector3(transform.position.x, transform.position.y, startPos.z + offset);
                break;
        }
    }
}