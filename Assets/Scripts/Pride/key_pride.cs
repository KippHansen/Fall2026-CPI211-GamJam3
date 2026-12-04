using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private Door door; 

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;

        if (door == null)
        {
            Debug.LogError($"{name} has no Door assigned.", this);
            return;
        }

        collected = true;
        door.CollectKey();
        Destroy(gameObject);
    }
}