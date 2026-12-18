using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    public GameManager manager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            manager.Win();
        }
    }
}