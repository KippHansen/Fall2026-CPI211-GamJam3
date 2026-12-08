using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float travelTime = 3f;
    [SerializeField] private float pauseTime = 1f;

    private float timer = 0f;
    private float overTimePercent;
    private Vector3 start;
    private Vector3 end;

    void Start()
    {
        if (travelTime <= 0f) travelTime = 0.01f;
        overTimePercent = 1.0f + (pauseTime / travelTime);
        start = pointA.position;
        end = pointB.position;
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        float percent = timer / travelTime;

        transform.position = Vector3.Lerp(start, end, percent);

        if (percent >= overTimePercent)
        {
            Vector3 temp = start;
            start = end;
            end = temp;
            timer = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }
}
