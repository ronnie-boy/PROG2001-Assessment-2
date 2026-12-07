
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Load Level 1
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level_1");
    }

    // Load Level 2
    public void LoadMazeLevel()
    {
        SceneManager.LoadScene("Maze_Lvl");
    }

    // Return to Main Menu
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Shared_Menu");
    }

    // Quit the game
    public void QuitGame()
    {
        Debug.Log("Quitting Petrus POV...");
        Application.Quit();
    }
}
