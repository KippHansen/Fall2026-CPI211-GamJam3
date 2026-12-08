using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using Mono.Cecil.Cil;
using UnityEngine.UIElements;
using System.Collections;
using UnityEngine.SceneManagement;


public class Sloth_ChoreList : MonoBehaviour
{
    // intro
    public GameObject instructionPanel;
    public GameObject ChoresPanel;
    public GameObject winPanel;
 // items in room
 public TMP_Text   CactusText;
  public TMP_Text   GuitarText;
   public TMP_Text   toothbrushText;  
   public TMP_Text   green_plantText;
   public AudioSource ding;

   //floor clearing requirements
   public int ChoresNeeded;
   public int ChoresDone=0;
   // to block the player from leaving early
   public GameObject exitBarrier;

   // music and  sounds
   public AudioSource winSound;
   public AudioSource bgmSource;

void Start()
    {
        
        if(instructionPanel != null)
        { // turns on instructions and freezes the room/gameplay
            instructionPanel.SetActive(true);
            Time.timeScale =0f;
        }
        if(ChoresPanel != null)
        {
            ChoresPanel.SetActive(false);
        }
        if(winPanel != null)
        {
            winPanel.SetActive(false);
        }
        if(CactusText != null ) {
            CactusText.text = "-water the Cactus";
        }
        if(GuitarText.text != null ) {
            GuitarText.text = "-Practice guitar";
        }
        if(toothbrushText != null ) {
            toothbrushText.text = "-Brush your teeth";
        }
        if(green_plantText != null ) {
            green_plantText.text = "-Water the green plant";
        }
    }

public void Update()
    {
        if(instructionPanel != null){
            if (Input.GetKeyDown(KeyCode.Space))
            {
                closePage();
            }
        }
    }

    public void closePage()
    {
        //closes panel
        instructionPanel.SetActive(false);
        // resumes game time
        Time.timeScale=1f;
        ChoresPanel.SetActive(true);

    }
     

    
        public void checkChore(TMP_Text choreText)
    {
        if(choreText != null)
        {
            choreText.text = "<s>" + choreText.text+ "<s>";
        }
        if(ding != null)
        {
            ding.Play();
        }
        ChoresDone++;
        if(ChoresDone >= ChoresNeeded)
        {
            StartCoroutine(Win());
        }
    }

    IEnumerator Win()
    {           
         winPanel.SetActive(true);
         winSound.Play();

        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }
    }

   

