using UnityEngine;
using System.Collections;

public class sloth_boost : MonoBehaviour
{
    private float speedmultiplier =1.80f;
    private float duration=4f;
    private bool collected = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if (collected)
        {
            return;
        }
        player_controller player = other.GetComponentInParent<player_controller>();
        if(player!= null)
        {
            collected=true;
            StartCoroutine(boost(player));
        }
    }
    
        
    

    // Update is called once per frame
IEnumerator boost(player_controller player){

    foreach(Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = false;
        }
        foreach(Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled =false;
        }


 float ogwalk= player.walk_speed;
 float ogrun = player.run_speed;

    
       player.walk_speed *= speedmultiplier;
       player.run_speed *= speedmultiplier;

       yield return new WaitForSeconds(duration);
       player.walk_speed = ogwalk;
       player.run_speed = ogrun;

       Destroy(gameObject);
    }
}
