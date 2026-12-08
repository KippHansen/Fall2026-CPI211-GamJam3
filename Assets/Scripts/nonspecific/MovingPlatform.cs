using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float travelTime = 3f;
    [SerializeField] private float pauseTime = 1f;

    private float timer = 0f;
    private float overTimePercent;
    private Vector3 start;
    private Vector3 end;
    private Vector3 lastPosition;

    private CharacterController playerController;
    private Collider solidCollider;
    private Collider triggerCollider;

    void Start()
    {
        if (travelTime <= 0f) travelTime = 0.01f;
        overTimePercent = 1.0f + (pauseTime / travelTime);
        start = pointA.position;
        end = pointB.position;
        lastPosition = transform.position;

        // Grab both the solid floor collider and the trigger collider
        foreach (Collider col in GetComponents<Collider>())
        {
            if (col.isTrigger)
                triggerCollider = col;
            else
                solidCollider = col;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float percent = timer / travelTime;

        transform.position = Vector3.Lerp(start, end, percent);

        Vector3 platformDelta = transform.position - lastPosition;

        if (playerController != null)
        {
            if (!IsPlayerStandingOnPlatform())
            {
                playerController = null;
            }
            else if (platformDelta != Vector3.zero)
            {
                playerController.Move(platformDelta);
            }
        }

        lastPosition = transform.position;

        if (percent >= overTimePercent)
        {
            Vector3 temp = start;
            start = end;
            end = temp;
            timer = 0f;
        }
    }

    private bool IsPlayerStandingOnPlatform()
    {
        if (playerController == null || triggerCollider == null)
            return false;

        // 1. Must still overlap the trigger volume
        if (!triggerCollider.bounds.Intersects(playerController.bounds))
            return false;

        // 2. Player's feet must be above (or within 0.15 units of) the solid top surface
        if (solidCollider != null)
        {
            float platformTopY = solidCollider.bounds.max.y;
            float playerFeetY = playerController.bounds.min.y;
            if (playerFeetY < platformTopY - 0.15f)
                return false;
        }

        return true;
    }

    private void OnTriggerEnter(Collider other)
    {
        CharacterController cc = other.GetComponentInParent<CharacterController>();
        if (cc != null)
        {
            playerController = cc;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CharacterController cc = other.GetComponentInParent<CharacterController>();
        if (cc != null && cc == playerController)
        {
            playerController = null;
        }
    }
}
