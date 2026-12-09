using UnityEngine;
using UnityEngine.InputSystem;

public class SonarButton : MonoBehaviour
{
    [Header("Script is on the mech on the map")]
    [SerializeField] private SonarScript sonar;

    [Header("Script is on the enginecontrol gameobject")]
    [SerializeField] private EngineControlScript engine;

    [Header("How long the enemies are visible after being detected by sonar")]
    public float timeVisible = 5f;
    private Camera maincam;
    private CameraController cam;
    public Material inUseMaterial;
    public Material canUseMaterial;
    public Material controlOffMaterial;
    [HideInInspector]public bool sonarStarted;

    [SerializeField] private OnOffButton OnOff;

    private void Start()
    {
        maincam = Camera.main;
        cam = maincam.GetComponent<CameraController>();
        sonarStarted = false;
    }


    private void OnMouseDown()
    {
        if (!engine.engineoverheated && OnOff.isOn)
        {
            sonar.FindObjectsInRange(timeVisible);
            gameObject.GetComponent<MeshRenderer>().material = inUseMaterial;
        }
        else
        {
            Debug.Log("Cannot use sonar while engine is overheated or off");
            
        }

    }

    public void OnUseSonar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (cam.lookingatConsole)
            {
                if (!engine.engineoverheated && OnOff.isOn)
                {
                    sonar.FindObjectsInRange(timeVisible);
                    gameObject.GetComponent<MeshRenderer>().material = inUseMaterial;
                }
                else
                {
                    Debug.Log("Cannot use sonar while engine is overheated or off");
                }
            }
        }
 

    }

}
