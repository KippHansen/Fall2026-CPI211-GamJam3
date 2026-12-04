using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private int keysRequired = 3;

    private int keysCollected = 0;

    public void CollectKey()
    {
        keysCollected++;
        Debug.Log($"Keys collected: {keysCollected}/{keysRequired}");

        if (keysCollected >= keysRequired)
        {
            gameObject.SetActive(false); 
        }
    }
}