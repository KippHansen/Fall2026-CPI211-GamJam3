using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door_Trigger : MonoBehaviour
{
    public int doorIndex;
    public Dialogue_script dialogueScript;
    public Transform loopedspawn;

    IEnumerator OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            int answer = dialogueScript.doorOutcomes[doorIndex];
            GetComponent<Collider>().enabled = false;

            // Hide door answers immediately so the player can't see them while reading feedback
            for (int i = 0; i < dialogueScript.doorTexts.Length; i++)
            {
                dialogueScript.doorTexts[i].gameObject.SetActive(false);
            }

            if (answer == 2) // Correct Answer
            {
                dialogueScript.floorScore += 2;
                dialogueScript.riddlesRemaining--; // Counts down 4 -> 3 -> 2 -> 1 -> 0
                dialogueScript.riddlenum++;
                dialogueScript.maintext.text = "Correct!";

                if (dialogueScript.riddlesRemaining <= 0)
                {
                    dialogueScript.maintext.text = "CONGRATULATIONS YOU HAVE AVOIDED DAMNATION";
                    yield return new WaitForSeconds(2.0f);
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    SceneManager.LoadSceneAsync("Staircase_4");
                    yield break; // Stop here so we don't teleport after winning
                }
                else
                {
                    yield return new WaitForSeconds(2.0f);
                    dialogueScript.maintext.text = "Answer " + dialogueScript.riddlesRemaining + " more to proceed...";
                    yield return new WaitForSeconds(2.0f);
                }
            }
            else if (answer == 1) // Slightly Wrong Answer
            {
                dialogueScript.floorScore += 1;
                dialogueScript.maintext.text = "A good answer....";
                yield return new WaitForSeconds(2.0f);
                dialogueScript.maintext.text = "But Wrong. Still " + dialogueScript.riddlesRemaining + " left...";
                yield return new WaitForSeconds(2.0f);
            }
            else if (answer == 0) // Dumb Answer
            {
                dialogueScript.floorScore += 0;
                dialogueScript.maintext.text = "Incorrect. Still " + dialogueScript.riddlesRemaining + " left...";
                yield return new WaitForSeconds(2.0f);
            }

            // Teleport player back to loopedspawn
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
            }
            other.transform.position = loopedspawn.position;
            if (cc != null)
            {
                cc.enabled = true;
            }

            // Re-enable this door's collider and immediately load the next riddle
            GetComponent<Collider>().enabled = true;
            dialogueScript.RunRiddle();
        }
    }
}
