using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void LoadLevel() // Load the first level.
    {
        SceneManager.LoadScene("Level1"); // Load level 1.
        Time.timeScale = 1; // Unpause the game.
    }

    public void QuitGame() // Quit the game.
    {
        Application.Quit(); // Quit.
    }

    private void Start()
    {
        Cursor.visible = true; // Set the mouse cursor to visible on start.
    }
}