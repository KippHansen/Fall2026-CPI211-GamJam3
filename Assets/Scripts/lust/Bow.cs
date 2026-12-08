using UnityEngine;

public class Bow : MonoBehaviour
{
    [Header("References")]
    public GameObject arrowPrefab;
    public GameObject dummyArrow;
    public Transform firePoint;        // On the bow/hand (where the arrow spawns in 3rd person)
    public Transform steadyAimOrigin;  // Steady empty object on Player body at chest height (does NOT animate)
    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;
    public RectTransform crosshairUI;


    [Header("Animators")]
    public Animator characterAnimator;
    public Animator bowAnimator;

    [Header("Settings")]
    public float shootForce = 35f;
    public float fireCooldown = 1.35f;
    public float maxAimDistance = 100f;
    public bool useArrowGravity = true;
    public LayerMask aimIgnoreLayers;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Time.timeScale == 0f) return;
        UpdateCrosshair();

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            StartShot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    Camera GetActiveCamera()
    {
        bool thirdActive = thirdPersonCamera != null && thirdPersonCamera.gameObject.activeInHierarchy && thirdPersonCamera.enabled;
        bool firstActive = firstPersonCamera != null && firstPersonCamera.gameObject.activeInHierarchy && firstPersonCamera.enabled;

        if (thirdActive && !firstActive) return thirdPersonCamera;
        if (firstActive && !thirdActive) return firstPersonCamera;

        Camera mainCam = Camera.main;
        if (mainCam == firstPersonCamera) return firstPersonCamera;
        if (mainCam == thirdPersonCamera) return thirdPersonCamera;

        if (thirdActive && firstActive)
        {
            return thirdPersonCamera.depth > firstPersonCamera.depth ? thirdPersonCamera : firstPersonCamera;
        }

        return mainCam;
    }

    Transform GetAimOrigin(Camera activeCam)
    {
        if (activeCam == firstPersonCamera && firstPersonCamera != null)
        {
            return firstPersonCamera.transform;
        }
        return steadyAimOrigin != null ? steadyAimOrigin : firePoint;
    }

        Vector3 PredictImpactPoint(Vector3 startPos, Vector3 direction)
    {
        float fallbackDistance = 12f;

        if (!useArrowGravity)
        {
            if (Physics.Raycast(startPos, direction, out RaycastHit straightHit, fallbackDistance, ~aimIgnoreLayers, QueryTriggerInteraction.Ignore))
                return straightHit.point;

            return startPos + direction * fallbackDistance;
        }

        // Simulate the arrow's gravity arc ONLY up to fallbackDistance (~25m)
        Vector3 currentPos = startPos;
        Vector3 currentVel = direction * shootForce;
        float timeStep = 0.02f;
        float traveledDistance = 0f;

        while (traveledDistance < fallbackDistance)
        {
            Vector3 nextPos = currentPos + currentVel * timeStep + 0.5f * Physics.gravity * (timeStep * timeStep);
            Vector3 segment = nextPos - currentPos;
            float segLen = segment.magnitude;

            if (Physics.Raycast(currentPos, segment.normalized, out RaycastHit hit, segLen, ~aimIgnoreLayers, QueryTriggerInteraction.Ignore))
            {
                return hit.point;
            }

            currentVel += Physics.gravity * timeStep;
            currentPos = nextPos;
            traveledDistance += segLen;
        }

        return currentPos;
    }


    void UpdateCrosshair()
    {
        Camera activeCam = GetActiveCamera();
        Transform origin = GetAimOrigin(activeCam);
        if (crosshairUI == null || activeCam == null || origin == null) return;

        Vector3 shootDir = activeCam.transform.forward;
        Vector3 impactPoint = PredictImpactPoint(origin.position, shootDir);
        Vector3 screenPos = activeCam.WorldToScreenPoint(impactPoint);

        if (screenPos.z > 0f)
        {
            crosshairUI.gameObject.SetActive(true);
            crosshairUI.position = screenPos;
        }
        else
        {
            crosshairUI.gameObject.SetActive(false);
        }
    }

    void StartShot()
    {
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Shoot");

        if (bowAnimator != null)
            bowAnimator.SetTrigger("Shoot");

        if (dummyArrow != null)
            dummyArrow.SetActive(true);
    }

    public void ReleaseArrow()
    {
        if (dummyArrow != null)
            dummyArrow.SetActive(false);

        Camera activeCam = GetActiveCamera();
        Transform origin = GetAimOrigin(activeCam);
        Vector3 shootDirection = activeCam != null ? activeCam.transform.forward : origin.forward;

        Vector3 spawnPos = (activeCam == firstPersonCamera && firstPersonCamera != null)
            ? firstPersonCamera.transform.position + firstPersonCamera.transform.forward * 0.5f
            : (firePoint != null ? firePoint.position : origin.position);

        Quaternion aimRotation = Quaternion.LookRotation(shootDirection) * Quaternion.Euler(90f, 0f, 0f);
        GameObject arrow = Instantiate(arrowPrefab, spawnPos, aimRotation);

        if (arrow.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.useGravity = useArrowGravity;
            rb.AddForce(shootDirection * shootForce, ForceMode.Impulse);
        }
    }
}
