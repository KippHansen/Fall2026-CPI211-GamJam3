using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue_script : MonoBehaviour
{
    public int floorScore;
    public int riddlenum = 1;
    public int riddlesRemaining = 4; // Tracks the countdown (4, 3, 2, 1)

    // For the text display
    public GameObject uiCanvas;
    public TextMeshProUGUI maintext;
    public TMP_Text[] doorTexts;

    // For the riddle bank
    public RiddleData[] riddles;
    public int[] doorOutcomes = new int[3];
    private List<RiddleData> availableRiddles = new List<RiddleData>();
    public RiddleData currentRiddle;

    private bool introPlayed = false;

    void Start()
    {
        availableRiddles = new List<RiddleData>(riddles);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !introPlayed)
        {
            introPlayed = true;
            uiCanvas.SetActive(true);
            StartCoroutine(PlayIntro());
            GetComponent<Collider>().enabled = false;
        }
    }

    IEnumerator PlayIntro()
    {
        maintext.text = "Welcome to the Wrath floor...";
        yield return new WaitForSeconds(2.0f);

        maintext.text = "To proceed....";
        yield return new WaitForSeconds(2.0f);

        maintext.text = "Answer " + riddlesRemaining + " Riddles correctly";
        yield return new WaitForSeconds(2.0f);

        maintext.text = "now...";
        yield return new WaitForSeconds(1.5f);

        maintext.text = "riddle me this?";
        yield return new WaitForSeconds(3.0f);

        RunRiddle();
    }

    // Changed to 'public' so Door_Trigger can call it for the next loop
    public void RunRiddle()
    {
        if (availableRiddles.Count == 0)
        {
            availableRiddles = new List<RiddleData>(riddles);
        }

        // Pick a random riddle
        int randomIndex = Random.Range(0, availableRiddles.Count);
        currentRiddle = availableRiddles[randomIndex];

        // Remove it immediately so it cannot repeat in the next loop
        availableRiddles.RemoveAt(randomIndex);

        maintext.text = "Riddle " + riddlenum + " (" + riddlesRemaining + " left):\n" + currentRiddle.question;

        // Shuffle the answers
        List<int> outcomes = new List<int> { 0, 1, 2 };
        for (int i = 0; i < outcomes.Count; i++)
        {
            int temp = outcomes[i];
            int rand = Random.Range(i, outcomes.Count);
            outcomes[i] = outcomes[rand];
            outcomes[rand] = temp;
        }

        // Assign shuffled answers to doors
        for (int i = 0; i < 3; i++)
        {
            doorOutcomes[i] = outcomes[i];
            if (outcomes[i] == 2)
            {
                doorTexts[i].text = currentRiddle.correctAnswer;
            }
            else if (outcomes[i] == 1)
            {
                doorTexts[i].text = currentRiddle.slightwrongAnswer;
            }
            else if (outcomes[i] == 0)
            {
                doorTexts[i].text = currentRiddle.dumbAnswer;
            }
            doorTexts[i].gameObject.SetActive(true);
        }
    }

    // Call this from your Door_Trigger script when the player enters a door
    public void SubmitAnswer(int doorIndex)
    {
        int chosenOutcome = doorOutcomes[doorIndex];

        if (chosenOutcome == 2) // Correct Answer
        {
            riddlesRemaining--;
            riddlenum++;
            floorScore++;

            if (riddlesRemaining > 0)
            {
                StartCoroutine(NextRiddleFeedback("Correct! Answer " + riddlesRemaining + " more..."));
            }
            else
            {
                maintext.text = "You have proven yourself. Proceed to the next floor!";
                HideDoorTexts();
            }
        }
        else // Wrong Answer (1 or 0)
        {
            StartCoroutine(NextRiddleFeedback("Wrong! Still " + riddlesRemaining + " left to go..."));
        }
    }

    IEnumerator NextRiddleFeedback(string message)
    {
        HideDoorTexts();
        maintext.text = message;
        yield return new WaitForSeconds(2.0f);
        RunRiddle();
    }

    void HideDoorTexts()
    {
        for (int i = 0; i < doorTexts.Length; i++)
        {
            doorTexts[i].gameObject.SetActive(false);
        }
    }

    public void removeRiddle()
    {
        if (availableRiddles.Contains(currentRiddle))
        {
            availableRiddles.Remove(currentRiddle);
        }
    }
}

[System.Serializable]
public class RiddleData
{
    public string question;
    public string correctAnswer;
    public string slightwrongAnswer;
    public string dumbAnswer;
}
