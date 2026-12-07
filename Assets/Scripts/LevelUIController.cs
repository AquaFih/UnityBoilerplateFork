using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUIController : MonoBehaviour
{
    public int lives;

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

    public void Kill()
    {
        lives--;
        if (lives == 0)
        {
            SceneManager.LoadScene("GameOver");
        }

    }
}
