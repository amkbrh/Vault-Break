using UnityEngine;

public class LaserReset : MonoBehaviour
{
    public Transform player;
    public SoundManager soundManager;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = player.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            soundManager.PlayLaser();
            player.position = startPosition;
            player.GetComponent<Rigidbody>().velocity = Vector3.zero;
        }
    }
}