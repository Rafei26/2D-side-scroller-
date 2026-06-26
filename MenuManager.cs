using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    public string fullGameStartScene = "Cutscene1";
    public string level1Scene = "Level1";
    public string level2Scene = "Level2";
    public string level3Scene = "Level3";
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip buttonClickSound;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }
    
    // FULL GAME 
    public void StartFullGame()
    {
        PlayClickSound();
        SceneManager.LoadScene(fullGameStartScene);
    }
    
    // LEVEL SELECTION 
    public void LoadLevel1()
    {
        PlayClickSound();
        SceneManager.LoadScene(level1Scene);
    }
    
    public void LoadLevel2()
    {
        PlayClickSound();
        SceneManager.LoadScene(level2Scene);
    }
    
    public void LoadLevel3()
    {
        PlayClickSound();
        SceneManager.LoadScene(level3Scene);
    }
    
    public void QuitGame()
    {
        PlayClickSound();
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    void PlayClickSound()
    {
        if (audioSource != null && buttonClickSound != null)
            audioSource.PlayOneShot(buttonClickSound);
    }
}