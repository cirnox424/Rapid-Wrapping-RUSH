using UnityEngine;
using UnityEngine.SceneManagement;

public class StationNavButton : MonoBehaviour
{
    public void GoToScene(string sceneName)
    {
        if (GiftManager.Instance != null)
        {
            GiftManager.Instance.SwitchScene(sceneName);
        }
        else
        {
            // Fallback so buttons still work if you hit Play from another scene!
            SceneManager.LoadScene(sceneName);
        }
    }
}
