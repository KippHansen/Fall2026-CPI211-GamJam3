using UnityEngine;

public class HardCourseDeath : MonoBehaviour
{
    [SerializeField] private Transform teleportDestination;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool matchDestinationRotation = true;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag(playerTag)) return;

        triggered = true;
        if (teleportDestination != null)
        {
            TeleportPlayer(other.transform);
            triggered = false;
        }
    }
    private void TeleportPlayer(Transform player)
    {
        // Unity's CharacterController overrides transform.position unless temporarily disabled
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        // Reset momentum if the player uses a Rigidbody
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        player.position = teleportDestination.position;

        if (matchDestinationRotation)
        {
            player.rotation = teleportDestination.rotation;
        }

        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}
