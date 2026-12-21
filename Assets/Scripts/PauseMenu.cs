using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("Interface")]
    public GameObject pausePanel;     // panneau Pause (Continue, Restart, Exit)
    public GameObject pauseButton;    // bouton Pause en haut à droite

    [Header("Références")]
    public PlayerCollision player;    // Amy (script PlayerCollision)

    bool paused;

    void Start()
    {
        paused = false;
        AudioListener.pause = false;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        // Le bouton Pause n'apparaît que pendant la course
        if (pauseButton != null)
        {
            bool show = !paused && CanPause();
            if (pauseButton.activeSelf != show) pauseButton.SetActive(show);
        }

        // Touche Échap : pause / reprendre
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (paused) Continue();
            else Pause();
        }
    }

    bool CanPause()
    {
        if (Time.timeScale <= 0f) return false;            // écran de départ ou compte à rebours
        if (player != null && player.IsDead) return false; // Amy est morte
        return true;
    }

    // --- Fonctions des boutons ---

    public void Pause()
    {
        if (paused || !CanPause()) return;
        paused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void Continue()
    {
        if (!paused) return;
        paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    // Restart : relance la partie directement avec le 3, 2, 1
    public void Restart()
    {
        StartScreen.restartDirect = true;
        ReloadScene();
    }

    // Exit : retour à l'écran de départ (Jouer / Exit)
    public void Exit()
    {
        StartScreen.restartDirect = false;
        ReloadScene();
    }

    void ReloadScene()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}