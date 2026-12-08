using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Level Settings")]
    [Tooltip("Leave empty to auto load next scene or type in scene name.")]
    public string nextSceneName = "";
    public float loadDelay = 1.5f;
    public float checkInterval = 0.5f;

    private bool levelCleared = false;
    private float nextCheckTime = 0f;

    void Update()
    {
        if (levelCleared || Time.time < nextCheckTime) return;
        nextCheckTime = Time.time + checkInterval;

        RicardioSpawner[] remainingSpawners = FindObjectsByType<RicardioSpawner>(FindObjectsSortMode.None);
        RicardioAI[] remainingCreatures = FindObjectsByType<RicardioAI>(FindObjectsSortMode.None);

        if (remainingSpawners.Length == 0 && remainingCreatures.Length == 0)
        {
            levelCleared = true;
            StartCoroutine(LoadNextLevel());
        }
    }

    IEnumerator LoadNextLevel()
    {
        Debug.Log("everything ded load next level");
        yield return new WaitForSeconds(loadDelay);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
            else
            {
                Debug.LogWarning("broken");
            }
        }
    }
}
