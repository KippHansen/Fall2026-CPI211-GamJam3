using UnityEngine;
using UnityEngine.UI;

public class InstructionPopup : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject instructionPanel;
    [Tooltip("Optional: Any HUD or objective panel to show after closing instructions.")]
    public GameObject gameplayHUD;

    void Start()
    {
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        if (gameplayHUD != null)
        {
            gameplayHUD.SetActive(false);
        }
    }

    void Update()
    {
        // Only listen for Spacebar while the instruction panel is actually open
        if (instructionPanel != null && instructionPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                CloseInstructions();
            }
        }
    }

    public void CloseInstructions()
    {
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(false);
        }

        if (gameplayHUD != null)
        {
            gameplayHUD.SetActive(true);
        }

        Time.timeScale = 1f;
    }
}
