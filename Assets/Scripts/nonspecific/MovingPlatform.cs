
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float travelTime;
    [SerializeField] private float pauseTime;
    private float timer = 0;
    private float overTimePercent;
    private Vector3 start;
    private Vector3 end;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        overTimePercent = 1.0f + (pauseTime / travelTime);
        start = pointA.position;
        end = pointB.position;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        float percent = timer / travelTime;

        transform.position = Vector3.Lerp(start, end, percent);

        if(percent >= overTimePercent)
        {
            Vector3 temp = start;
            start = end;
            end = temp;

            percent = 0;
            timer = 0;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Transform playerTransform = collision.gameObject.GetComponent<Transform>();  
            RaycastHit hitInfo;
            if(Physics.Raycast(playerTransform.position, -playerTransform.up, out hitInfo))
            {
                if(hitInfo.transform.gameObject == gameObject)
                {
                playerTransform.parent = transform;
                }
            }
            //collision.gameObject<Transform>().parent = gameObject.transform;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Transform>().parent = null;
        
        }
    }
}
