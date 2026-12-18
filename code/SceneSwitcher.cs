
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    // Call this from your UI Button's OnClick() event
    public void LoadSceneByName(string sceneName)
    {
        // Prevents reloading the exact same scene if you click its button again
        if (SceneManager.GetActiveScene().name == sceneName)
        {
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    // Optional: Cycle to the next scene in Build Settings order
    public void LoadNextSceneInLoop()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = (currentIndex + 1) % SceneManager.sceneCountInBuildSettings;
        SceneManager.LoadScene(nextIndex);
    }
}
