using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject homeScreen;
    public GameObject gameplayScreen;
    public GameObject gameoverScreen;

    public TMP_Text gameplayScore;
    public TMP_Text totalScore;

    int currentScore = 0;

    public

    void OnEnable()
    {
        TankGameEvents.OnGameEnded += ShowGameoverScreen;
        TankGameEvents.OnDroneDamaged += UpdateScore;
    }

    void OnDisable()
    {
        TankGameEvents.OnGameEnded -= ShowGameoverScreen;
        TankGameEvents.OnDroneDamaged -= UpdateScore;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowHomeScreen();
    }

    public void OnPlayButtonPressed()
    {
        UpdateScore();
        ShowGameplayScreen();
        TankGameEvents.OnGameStarted?.Invoke();

    }

    public void OnReplayButtonPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ShowHomeScreen()
    {
        HideAllScreens();
        homeScreen.SetActive(true);
    }

    void ShowGameplayScreen()
    {
        HideAllScreens();
        gameplayScreen.SetActive(true);
    }

    void ShowGameoverScreen()
    {
        HideAllScreens();
        gameoverScreen.SetActive(true);
        totalScore.text = currentScore.ToString();
    }

    void HideAllScreens()
    {
        homeScreen.SetActive(false);
        gameplayScreen.SetActive(false);
        gameoverScreen.SetActive(false);
    }

    void UpdateScore()
    {
        currentScore++;
        gameplayScore.text = currentScore.ToString();
    }
}
