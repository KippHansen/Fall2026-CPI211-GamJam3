using UnityEngine;
using UnityEngine.SceneManagement;

public class GoodEnding : MonoBehaviour
{
    [SerializeField] private string nextLevelName;

    private bool loading = false;

    private void OnCollisionEnter(Collision collision)
    {
        TryLoad(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryLoad(other.gameObject);
    }

    private void TryLoad(GameObject obj)
    {
        if (loading || !obj.CompareTag("Player")) return;

        loading = true;
        SceneManager.LoadScene(nextLevelName);
    }
}