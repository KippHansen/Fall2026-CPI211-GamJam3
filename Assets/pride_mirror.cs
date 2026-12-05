using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class pride_mirror : MonoBehaviour
{
    //raycasting variables
    public Transform playerCamera;
    public float raycastDistance = 15f;
    public string mirrorTag = "Mirror";

    // variable that sets how long before the player takes damage
    bool isLooking;
    public float stareDelay = 1.5f;
    // health variables
    public float tickDamage=  25f;
    public float maxHealth = 200f;

    //current variables
    private float currentHealth;
    private float currentStareTime= 0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        if(playerCamera == null && Camera.main !=null)
        {
            playerCamera = Camera.main.transform;
        }        
    }

    // Update is called once per frame
    void Update()
    {
        if ( playerCamera == null)
        {
            return;

        }
        //CreateS a raycast at the pov cameras position and facing forward
        Ray eyeLine = new Ray(playerCamera.position,playerCamera.forward);
        // make the cast visible for testing
        Debug.DrawRay(eyeLine.origin, eyeLine.direction * raycastDistance ,Color.red);
        isLooking = false;
        Debug.Log("no longer taking damage");
        if(Physics.Raycast(eyeLine, out RaycastHit hit, raycastDistance))
        {
            if(hit.collider.CompareTag(mirrorTag))
            {
             isLooking = true;
             currentStareTime += Time.deltaTime;
             if(currentStareTime >= stareDelay){
             drain();
             }
            }
            //delay of the tick damage
        }
        if (!isLooking)
        {
            currentStareTime =0f;
        }
    }

    private void drain()
    {
         currentHealth -= tickDamage * Time.deltaTime;
         Debug.Log("taking damage");

        if (currentHealth <= 0f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
