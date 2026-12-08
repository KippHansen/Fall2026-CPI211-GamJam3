using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrapChestInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string OpenChestText = "[E] to Open";
    private Animator controller;
    private AudioSource audioSource;

    private bool IsOpen = false;   

    [Header("Audio Settings")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private float soundDelay = 1.0f;

    [Header("Trap Settings")]
    [SerializeField] private GameObject youFoolPanel;
    [SerializeField] private float textDisplayDuration = 2.0f;

    [Tooltip("Exact name of the scene you want to load, e.g., Pride_Level")]
    [SerializeField] private string previousSceneName = "Pride_Level"; 
    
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
        StartCoroutine(TriggerGreedTrap());
    }

    private IEnumerator PlayDelayedSound()
    {
        yield return new WaitForSeconds(soundDelay);

        if (audioSource != null && openSound != null)
        {
            audioSource.PlayOneShot(openSound);
        }
    }

    private IEnumerator TriggerGreedTrap()
    {
        yield return new WaitForSeconds(3.0f);

        if (youFoolPanel != null)
        {
            youFoolPanel.SetActive(true);
        }

        yield return new WaitForSeconds(textDisplayDuration);

        if (!string.IsNullOrEmpty(previousSceneName))
        {
            SceneManager.LoadScene(previousSceneName);
        }
        else
        {
            Debug.LogError("Previous Scene Name is not set in the Inspector!");
        }
    }
}
