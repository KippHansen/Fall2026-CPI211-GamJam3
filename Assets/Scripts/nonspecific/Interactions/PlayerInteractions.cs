using UnityEngine;
using TMPro;

public class PlayerInteractions : MonoBehaviour
{
    [SerializeField] private float Range = 5f;
    [SerializeField] private Transform eyeOrigin; // Drag your face/eye object here
    [SerializeField] private LayerMask LayerMask;
    [SerializeField] private TMP_Text InteractionText;

    private Animator controller;

    private void Start()
    {
        controller = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        HandleRaycasting();
    }

    private void HandleRaycasting()
    {
        if (eyeOrigin == null || InteractionText == null) return;

        // Aims where the camera is looking, starting from your eye/face object
        Camera activeCam = Camera.main;
        Vector3 aimDirection = activeCam != null ? activeCam.transform.forward : eyeOrigin.forward;

        if (Physics.Raycast(eyeOrigin.position, aimDirection, out RaycastHit hit, Range, LayerMask, QueryTriggerInteraction.Ignore))
        {
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                InteractionText.text = interactable.InteractionText;

                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (controller != null) controller.SetTrigger("Interact");
                    interactable.Interact();
                }
                return;
            }
        }

        InteractionText.text = "";
    }
}
