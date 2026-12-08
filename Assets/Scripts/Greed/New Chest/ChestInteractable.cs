using System.Collections;
using UnityEngine;

public class ChestInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string OpenChestText = "[E] to Open";
    [SerializeField] private AudioClip openSound;
    [SerializeField] private float soundDelay = 1.0f;

    private Animator controller;
    private AudioSource audioSource;
    private bool IsOpen = false;

    void Start()
    {
        controller = GetComponentInChildren<Animator>();
        audioSource = GetComponentInChildren<AudioSource>();
    }

    public string InteractionText
    {
        get
        {
            return !IsOpen ? OpenChestText : "";
        }
    }

    public void Interact()
    {
        if (IsOpen) return;

        IsOpen = true;
        controller.SetBool("IsOpen", IsOpen);
        StartCoroutine(PlayDelayedSound());
    }

    private IEnumerator PlayDelayedSound()
    {
        yield return new WaitForSeconds(soundDelay);

        if (audioSource != null && openSound != null)
        {
            audioSource.PlayOneShot(openSound);
        }
    }
}
