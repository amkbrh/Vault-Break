using UnityEngine;

public class LaserMovement : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 2f;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.position = startPosition +
        Vector3.forward * Mathf.Sin(Time.time * speed) * distance;
    }
}
