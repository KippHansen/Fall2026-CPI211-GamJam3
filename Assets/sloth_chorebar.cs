using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class sloth_chorebar : MonoBehaviour
{
    //bar variables
    public float timeToComplete = 3f;
    public KeyCode interactKey = KeyCode.E;

    public Sloth_ChoreList choreList;
    public TMP_Text choretext;
    public Slider progressBar;
  public  GameObject holdPrompt;

  //bar progress variable
  private float currentProgress = 0f;
  private bool playerInRange = false;
  private bool completeion = false;
    void Start()
    {

        // object glow
        foreach(Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.material.EnableKeyword("_EMMISION");
            r.material.SetColor("_EmmisionColor",Color.yellow*2.0f);
        }
        if (choreList == null)
        //gets chores for the list
        {
            choreList=FindFirstObjectByType<Sloth_ChoreList>();
        }
if(progressBar != null)
// disable them at the begingin of the game
        {
            progressBar.gameObject.SetActive(false);
        }
        if(holdPrompt != null)
        {
            holdPrompt.SetActive(false);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(completeion || !playerInRange || Time.timeScale == 0f)
        {
            return;
        }
        if (Input.GetKey(interactKey))
        {
            currentProgress += Time.deltaTime;
            if(progressBar != null)
            {
                progressBar.gameObject.SetActive(true);
                progressBar.value=Mathf.Clamp01(currentProgress/timeToComplete);
            }
            if(currentProgress >= timeToComplete)
            {
                completeion =true;
                if(progressBar != null)
                {
                    progressBar.gameObject.SetActive(false);
                    foreach(Renderer r in GetComponentsInChildren<Renderer>())
                    {
                        r.material.SetColor("_EmmisionColor", Color.black);
                    }
                }
                if(holdPrompt != null)
                {
                    holdPrompt.SetActive(false);
                }
                if(choreList != null)
                {
                    choreList.checkChore(choretext);
                }
            }
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completeion)
        {
            return;
        }
        if(other.CompareTag("Player") )
        {
        playerInRange=true;
        if(holdPrompt != null)
            {
                holdPrompt.SetActive(true);
            }    
            if(progressBar != null && currentProgress > 0f)
            {
                progressBar.value=Mathf.Clamp01(currentProgress/timeToComplete);
                progressBar.gameObject.SetActive(true);
            }
        }
}

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if(progressBar!= null)
            {
                progressBar.gameObject.SetActive(false);
                
            }
            if(holdPrompt != null)
            {
                holdPrompt.SetActive(false);
            }
        }
}
}
