using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;

    public void pause()
    {
        pauseMenu.SetActive(true);
        Time.timeScale=0f;
    }

    public void home()
    {
        SceneManager.LoadScene(0);
        Time.timeScale=1f;
    }

    public void resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale=1f;
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale=1f;
    }

}
