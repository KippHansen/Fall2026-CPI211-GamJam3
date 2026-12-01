using UnityEngine;

public class BowAnimationRelay : MonoBehaviour
{
    public Bow bowScript;

    // Select this function in your Animation Event dropdown
    public void OnArrowRelease()
    {
        if (bowScript != null)
        {
            bowScript.ReleaseArrow();
        }
    }
}