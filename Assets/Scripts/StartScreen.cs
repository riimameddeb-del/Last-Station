using UnityEngine;
using TMPro;
using System.Collections;

public class StartScreen : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject instructionsPanel;   // panneau Instructions (texte + bouton Retour)
    public TextMeshProUGUI countdownText;
    public int countdownFrom = 3;

    [Header("Compteurs affichés au début de la partie")]
    public GameObject coinsText;   // texte des pièces
    public GameObject stepsText;   // texte des pas

    // Mis à true par le bouton Restart (Pause ou Game Over) : on saute l'écran Jouer
    public static bool restartDirect;

    void Start()
    {
        // Le jeu est figé tant que le joueur n'a pas cliqué sur Jouer
        Time.timeScale = 0f;
        countdownText.gameObject.SetActive(false);
        if (instructionsPanel != null) instructionsPanel.SetActive(false);

        // Compteurs cachés avant le début
        if (coinsText != null) coinsText.SetActive(false);
        if (stepsText != null) stepsText.SetActive(false);

        if (restartDirect)
        {
            restartDirect = false;
            startPanel.SetActive(false);
            StartCoroutine(Countdown());   // directement 3, 2, 1
        }
        else
        {
            startPanel.SetActive(true);    // écran Jouer / Instructions / Exit
        }
    }

    public void OnPlayClicked()
    {
        StartCoroutine(Countdown());
    }

    public void OnInstructionsClicked()
    {
        startPanel.SetActive(false);
        if (instructionsPanel != null) instructionsPanel.SetActive(true);
    }

    public void OnBackClicked()
    {
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        startPanel.SetActive(true);
    }

    IEnumerator Countdown()
    {
        startPanel.SetActive(false);
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        countdownText.gameObject.SetActive(true);

        // Les compteurs apparaissent en même temps que le 3, 2, 1
        if (coinsText != null) coinsText.SetActive(true);
        if (stepsText != null) stepsText.SetActive(true);

        for (int i = countdownFrom; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }

        countdownText.gameObject.SetActive(false);
        Time.timeScale = 1f;   // la course démarre
    }

    public void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}