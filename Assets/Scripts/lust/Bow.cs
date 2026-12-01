using UnityEngine;

public class Bow : MonoBehaviour
{
    [Header("References")]
    public GameObject arrowPrefab;
    public Transform firePoint;
    public Camera aimCamera;

    [Header("Settings")]
    public float shootForce = 35f;
    public float fireCooldown = 0.4f;
    public float maxAimDistance = 100f;
    public LayerMask aimIgnoreLayers;

    private float nextFireTime = 0f;

    void Start()
    {
        if (aimCamera == null)
        {
            aimCamera = Camera.main;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void Shoot()
    {
        Vector3 shootDirection = firePoint.forward;

        if (aimCamera != null)
        {
            Ray centerRay = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 targetPoint;

            if (Physics.Raycast(centerRay, out RaycastHit hit, maxAimDistance, ~aimIgnoreLayers, QueryTriggerInteraction.Ignore))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = centerRay.GetPoint(maxAimDistance);
            }

            shootDirection = (targetPoint - firePoint.position).normalized;
        }
        Quaternion aimRotation = Quaternion.LookRotation(shootDirection) * Quaternion.Euler(90f, 0f, 0f);
        GameObject arrow = Instantiate(arrowPrefab, firePoint.position, aimRotation);
        if (arrow.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(shootDirection * shootForce, ForceMode.Impulse);
        }
    }
}