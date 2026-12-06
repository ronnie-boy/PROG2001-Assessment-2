
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1_Park");
    }

    public void LoadMazeLevel()
    {
        SceneManager.LoadScene("MazeLvl_1");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Petrus POV...");
        Application.Quit();
    }
}
