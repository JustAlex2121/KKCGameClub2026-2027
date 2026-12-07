using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{

    [SerializeField] private string gameSceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GameRestart()
    {
        StartCoroutine(LoadAfterDelay(gameSceneName, .5f));
    }

    private IEnumerator LoadAfterDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay); // Wait for the specified time
        SceneManager.LoadScene(sceneName);    // Load the scene
    }
}
