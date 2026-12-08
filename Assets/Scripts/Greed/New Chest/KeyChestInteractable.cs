using System.Collections;
using UnityEngine;

public class KeyChestInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string OpenChestText = "[E] to Open";
    private Animator controller;
    private AudioSource audioSource;
    private bool IsOpen = false;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip chestOpenSound;
    [SerializeField] private float chestSoundDelay = 1.0f;
    [SerializeField] private AudioClip gateOpenSound;

    [Header("Gate Settings")]
    [SerializeField] private GameObject gateObject;
    [SerializeField] private float openDelay = 0.5f;
    [SerializeField] private bool disableGate = false;
    [SerializeField] private float moveUpDistance = 5.0f;
    [SerializeField] private float moveDuration = 3.0f;

    void Start()
    {
        controller = GetComponentInChildren<Animator>();
        audioSource = GetComponentInChildren<AudioSource>();
    }

    public string InteractionText
    {
        get { return !IsOpen ? OpenChestText : ""; }
    }

    public void Interact()
    {
        if (IsOpen) return;

        IsOpen = true;
        controller.SetBool("IsOpen", IsOpen);

        // Plays immediately when E is pressed (at the start of openDelay)
        if (audioSource != null && gateOpenSound != null)
        {
            audioSource.PlayOneShot(gateOpenSound);
        }

        // Plays after chestSoundDelay (1 second)
        StartCoroutine(PlayDelayedChestSound());
        StartCoroutine(OpenChestAndGate());
    }

    private IEnumerator PlayDelayedChestSound()
    {
        yield return new WaitForSeconds(chestSoundDelay);

        if (audioSource != null && chestOpenSound != null)
        {
            audioSource.PlayOneShot(chestOpenSound);
        }
    }

    private IEnumerator OpenChestAndGate()
    {
        yield return new WaitForSeconds(openDelay);

        if (gateObject != null)
        {
            if (disableGate)
            {
                gateObject.SetActive(false);
            }
            else
            {
                Vector3 startPos = gateObject.transform.position;
                Vector3 endPos = startPos + Vector3.up * moveUpDistance;
                float progress = 0f;

                while (progress < 1f)
                {
                    progress += Time.deltaTime / moveDuration;
                    gateObject.transform.position = Vector3.Lerp(startPos, endPos, progress);
                    yield return null;
                }
            }
        }
        else
        {
            Debug.LogWarning("Gate Object is not assigned on " + gameObject.name);
        }
    }
}
