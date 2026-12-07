using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterNextLevel : MonoBehaviour
{
    public int level = 1;

    void OnTriggerEnter(Collider collider)
    {
        SceneManager.LoadScene(level);
    }
}
