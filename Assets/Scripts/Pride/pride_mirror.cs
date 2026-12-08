using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class pride_mirror : MonoBehaviour
{
    //raycasting variables
    public Transform face;
    public float raycastDistance = 15f;
    public string mirrorTag = "Mirror";

    // variable that sets how long before the player takes damage
    bool isLooking;
    public float stareDelay = 1.5f;

    // damage variables
    public int tickDamage=  25;

    //current variables
    private PlayerHealth playerHealth;
    private float currentStareTime= 0f;
    private float damageAccumulator = 0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = GetComponentInParent<PlayerHealth>();
        if (face == null)
        {
            Transform foundFace = transform.Find("face");
            if (foundFace != null)
            {
                face = foundFace;
            }
            else
            {
                Debug.LogWarning("Assign the 'face' Transform in the Inspector on " + gameObject.name);
            }
        }       
    }

    // Update is called once per frame
    void Update()
    {
        if ( face == null)
        {
            return;

        }
        //CreateS a raycast at the pov cameras position and facing forward
        Ray eyeLine = new Ray(face.position,face.forward);
        // make the cast visible for testing
        Debug.DrawRay(eyeLine.origin, eyeLine.direction * raycastDistance ,Color.red);
        
        bool isLooking = false;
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
            damageAccumulator = 0f;
        }
    }

    private void drain()
    {
         damageAccumulator += tickDamage * Time.deltaTime;
        if (damageAccumulator >= 1f)
        {
            int damageToApply = Mathf.FloorToInt(damageAccumulator);
            playerHealth.TakeDamage(damageToApply);
            damageAccumulator -= damageToApply;
        }
    }
}
