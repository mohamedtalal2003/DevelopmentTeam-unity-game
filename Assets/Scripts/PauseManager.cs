using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PauseManager : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject pausePanel; // Drag your 'PausePanel' here

    private bool isPaused = false;

    void Update()
    {
        // Optional: Allow pressing "Escape" key to toggle pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true); // Show the menu
        Time.timeScale = 0f;        // FREEZE TIME (Stops physics/movement)
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false); // Hide the menu
        Time.timeScale = 1f;         // UNFREEZE TIME (Game continues)
    }

    public void LoadMainMenu()
    {
        // CRITICAL: Always unfreeze time before leaving the scene!
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Load Scene 0 (Main Menu)
    }
}
