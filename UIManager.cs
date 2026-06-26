using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public TMP_Text killsText;
    public Slider playerHealthSlider;

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject winPanel;
    public GameObject losePanel;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ShowStartScreen(true);
        ShowWinScreen(false);
        ShowLoseScreen(false);
        UpdateKills(0, 10);
    }

    public void UpdateKills(int current, int max)
    {
        if (killsText != null)
            killsText.text = "Kills: " + current + "/" + max;
    }

    public void UpdatePlayerHealth(int current, int max)
    {
        if (playerHealthSlider == null) return;

        playerHealthSlider.maxValue = max;
        playerHealthSlider.value = current;
    }

    public void ShowStartScreen(bool show)
    {
        if (startPanel != null)
            startPanel.SetActive(show);
    }

    public void ShowWinScreen(bool show)
    {
        if (winPanel != null)
            winPanel.SetActive(show);
    }

    public void ShowLoseScreen(bool show)
    {
        if (losePanel != null)
            losePanel.SetActive(show);
    }

    public void OnStartButton()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.StartGame();
    }

    public void OnPlayAgainButton()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartGame();
    }
}