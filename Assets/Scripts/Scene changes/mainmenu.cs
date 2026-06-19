using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class mainmenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void Resume () 
    {
        SceneManager.LoadSceneAsync(1);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }
    void Pause ()
    {
        SceneManager.LoadSceneAsync(3);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void LoadMenu()

    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(0);
    }

    public void LoadSettings()

    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(2);
    }

}