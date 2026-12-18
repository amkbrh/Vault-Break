using UnityEngine;

public class Keycard : MonoBehaviour
{
    public GameObject door;
    public GameManager manager;
    public SoundManager soundManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GetComponent<Collider>().enabled = false;
            soundManager.PlayKeycard();
            manager.CollectKeycard();
            Destroy(door);
            Destroy(gameObject);
        }
    }
}