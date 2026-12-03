using UnityEngine;

public class SonarButton : MonoBehaviour
{
    [Header("Script is on the mech on the map")]
    [SerializeField] private SonarScript sonar;

    [Header("Script is on the enginecontrol gameobject")]
    [SerializeField] private EngineControlScript engine;

    [Header("How long the enemies are visible after being detected by sonar")]
    public float timeVisible = 5f;

    //add engine control script so that button can't be used when engine is overheated

    private void OnMouseDown()
    {
        if (!engine.engineoverheated)
        {
            sonar.FindObjectsInRange(timeVisible);
        }
        else
        {
            Debug.Log("Cannot use sonar while engine is overheated");
        }

    }
        
}
