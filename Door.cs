using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string nextSceneName; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only allow if player touches
        if (!other.CompareTag("Player"))
            return;

        // Check if requirement is met
        if (GameManager.Instance == null || !GameManager.Instance.CanOpenDoor)
            return;

        // If last level, show win screen
        if (string.IsNullOrEmpty(nextSceneName))
        {
            GameManager.Instance.WinGame();
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}