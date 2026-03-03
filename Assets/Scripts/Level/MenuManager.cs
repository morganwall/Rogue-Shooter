using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject Player; // Reference to the player.
    [SerializeField] private GameObject Timer; // Reference to the timer.
    [SerializeField] private GameObject PauseMenu; // Reference to the pause menu.
    [SerializeField] private GameObject GameOverMenu; // Reference to the game over menu.
    [SerializeField] private Text GameOverTimer; // Reference to the game over menu timer text.
    private HealthManager healthManager; // Reference to the player's health manager.
    private bool paused = false; // Game pause state.

    private void ShowPauseMenu() // Show pause menu.
    {
        if (Input.GetKeyUp(KeyCode.Escape)) // Check if Escape is released.
        {
            paused = !paused; // Set paused to the opposite of it's current value.

            if (paused) // If the game should now be paused.
            {
                Cursor.visible = true; // Show cursor.
                Timer.GetComponent<LevelTimer>().enabled = false; // Hide the level timer.
                                                                  // Show pause menu.
                PauseMenu.SetActive(true); // Show the pause menu.
                                           // Stop the game.
                Time.timeScale = 0; // Set the time scale to 0, so that the game is frozen.
            }
            else
            {
                Cursor.visible = false; // Hide cursor.
                Timer.GetComponent<LevelTimer>().enabled = true; // Show the level timer.
                                                                 // Hide pause menu.
                PauseMenu.SetActive(false); // Hide the pause menu.
                                            // Resume the game.
                Time.timeScale = 1; // Set the time scale back to 1.
            }
        }
    }

    private void ShowGameOverMenu() // Show game over menu.
    {
        Cursor.visible = true; // Make sure the cursor is shown.
        GameOverMenu.SetActive(true); // Show the game over menu.
        Time.timeScale = 0; // Pause the game.
    }

    private void UpdateGameOverTime() // Update the game over menu timer.
    {
        GameOverTimer.text = Timer.GetComponent<Text>().text; // Set the game over timer text equal to the in game timer text.
    }

    private void Start()
    {
        healthManager = Player.GetComponent<HealthManager>(); // Get the player's health manager.
    }

    private void Update()
    {
        ShowPauseMenu();

        if (healthManager.isDead && !paused) // Check if the player is dead. If they are, show the game over menu.
        {
            ShowGameOverMenu();
            UpdateGameOverTime();
        }
    }

    // Called when the quit button is pressed.
    public void OnQuit()
    {
        SceneManager.LoadScene("MainMenu"); // Load main menu.
    }
}
