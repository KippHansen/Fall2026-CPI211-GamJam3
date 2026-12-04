
using System.Collections;
using TMPro;
using UnityEngine;
 

public class TriggerText : MonoBehaviour
{
    [SerializeField] private TMP_Text textBox;               // drag your UI text here
    [SerializeField, TextArea] private string message = "Take the right to end the game, or prove your worth and take the left!";
    [SerializeField] private float secondsOnScreen = 3f;

    private bool used = false;

    private void Start()
    {
        if (textBox != null) textBox.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used || !other.CompareTag("Player")) return;

        if (textBox == null)
        {
            Debug.LogError($"{name} has no Text Box assigned.", this);
            return;
        }

        used = true; // only happens once
        StartCoroutine(ShowMessage());
    }

    private IEnumerator ShowMessage()
    {
        textBox.text = message;
        textBox.gameObject.SetActive(true);

        yield return new WaitForSeconds(secondsOnScreen);

        textBox.gameObject.SetActive(false);
    }
}
