using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Goal")]
    public int killsToWin = 10;

    public bool GameStarted { get; private set; }

    private int kills;
    private bool gameEnded;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        kills = 0;
        gameEnded = false;
        GameStarted = false;

        Time.timeScale = 0f;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowStartScreen(true);
            UIManager.Instance.ShowWinScreen(false);
            UIManager.Instance.ShowLoseScreen(false);
            UIManager.Instance.UpdateKills(kills, killsToWin);
        }
    }

    public void StartGame()
    {
        GameStarted = true;
        Time.timeScale = 1f;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowStartScreen(false);
    }

    public void RegisterKill()
    {
        if (gameEnded) return;

        kills++;

        if (UIManager.Instance != null)
            UIManager.Instance.UpdateKills(kills, killsToWin);
    }

    public bool CanOpenDoor => kills >= killsToWin;

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        Time.timeScale = 0f;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowWinScreen(true);
    }

    public void LoseGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        Time.timeScale = 0f;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowLoseScreen(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 🔥 NEW (for next levels)
    public void LoadNextLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}