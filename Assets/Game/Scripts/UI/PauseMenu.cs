using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    private bool isPaused = false;

    private void Start()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseMenuUI != null)
        {
            StylePauseMenu();
            pauseMenuUI.SetActive(false);
        }
    }

    private void StylePauseMenu()
    {
        Transform card = pauseMenuUI.transform.Find("OptionsMenu");
        if (card == null && pauseMenuUI.transform.childCount > 0)
        {
            card = pauseMenuUI.transform.GetChild(0);
        }

        if (card != null)
        {
            Image img = card.GetComponent<Image>();
            if (img == null) img = card.gameObject.AddComponent<Image>();
            img.color = new Color(0.05f, 0.05f, 0.08f, 0.9f);

            Outline ol = card.GetComponent<Outline>();
            if (ol == null) ol = card.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
            ol.effectDistance = new Vector2(3f, -3f);
        }

        UIButtonEffect.AttachToAllButtons(pauseMenuUI.transform);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pauseMenuUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
