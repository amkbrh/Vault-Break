using UnityEngine;

public class KeycardAnimation : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public float floatHeight = 0.15f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        transform.position = startPosition +
        Vector3.up * Mathf.Sin(Time.time * 3f) * floatHeight;
    }
}
