using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUIController : MonoBehaviour
{
    public TextMeshProUGUI countText;

    void Update()
    {
        countText.text = "Star Count: " + Collectible.collectibleCount.ToString();
    }

    public void ReturnToMenu(string sceneName)
    {
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                    Application.Quit();
        #endif
    }
}
