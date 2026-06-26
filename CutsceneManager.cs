using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    [System.Serializable]
    public class CutsceneSlide
    {
        public Sprite backgroundImage;
        public string dialogueText;
        public float displayTime = 3f;
    }

    [Header("Cutscene Settings")]
    public CutsceneSlide[] slides;
    public string nextSceneName;  // Leave blank for Win Screen
    public bool autoAdvance = true;
    
    [Header("UI References")]
    public Image backgroundImage;
    public TextMeshProUGUI dialogueText;
    public GameObject skipButton;
    public GameObject nextButton;
    
    private int currentSlideIndex = 0;
    private Coroutine autoAdvanceCoroutine;
    
    void Start()
    {
        Time.timeScale = 1f;
        currentSlideIndex = 0;
        
        if (slides.Length > 0)
            ShowSlide(0);
    }
    
    void ShowSlide(int index)
    {
        if (index >= slides.Length)
        {
            EndCutscene();
            return;
        }
        
        CutsceneSlide slide = slides[index];
        
        if (backgroundImage != null && slide.backgroundImage != null)
            backgroundImage.sprite = slide.backgroundImage;
        if (dialogueText != null)
            dialogueText.text = slide.dialogueText;
        
        if (autoAdvance)
        {
            if (autoAdvanceCoroutine != null)
                StopCoroutine(autoAdvanceCoroutine);
            autoAdvanceCoroutine = StartCoroutine(AutoAdvance(slide.displayTime));
        }
    }
    
    IEnumerator AutoAdvance(float delay)
    {
        yield return new WaitForSeconds(delay);
        NextSlide();
    }
    
    public void NextSlide()
    {
        if (autoAdvanceCoroutine != null)
            StopCoroutine(autoAdvanceCoroutine);
        
        currentSlideIndex++;
        ShowSlide(currentSlideIndex);
    }
    
    public void SkipCutscene()
    {
        if (autoAdvanceCoroutine != null)
            StopCoroutine(autoAdvanceCoroutine);
        EndCutscene();
    }
    
    void EndCutscene()
    {
        // If nextSceneName is set, load that scene
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // No scene specified, show Win Screen
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowWinScreen(true);
            }
            else
            {
                Debug.Log("Game Complete! You Won!");
            }
        }
    }
}