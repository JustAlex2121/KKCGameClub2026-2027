using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    //public string targetTag = "Lever";
    private string currentTag;

    public float transitionSpeed = 5f;
    private Vector3 cameraOffset;
    private Vector3 cameraRotation;


    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Transform currentTarget;
    public bool isLocked = false;
    public bool returnPos = false;
    private bool storedPos;
    private bool ranroutine;
    public Image reticle;
    public MeshRenderer playerrender;
    public Collider playercollider;

    public MeshRenderer rotationTrackRenderer;
    public Collider rotationTrackCollider;
    private GameObject triggerarea;

    private CameraTriggerArea area;
    [SerializeField] private bool lookdown;
    public bool lookingatConsole;
    public bool lookingatEngine;
    private UICenter ui;
    private bool consoleTutorialHidden;
    private bool rodTutorialHidden;
    private bool valveTutorialHidden;
    private bool altTextDisplayed;
    private string engineType;

    private void Start()
    {
        ui = GameObject.FindWithTag("Canvas").GetComponent<UICenter>();
        consoleTutorialHidden = false;
        rodTutorialHidden = false;
        valveTutorialHidden = false;

        altTextDisplayed = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }

        if (Input.GetKeyDown(KeyCode.F) && isLocked)
        {
            if (ranroutine)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                isLocked = false;
                currentTarget = null;
                returnPos = true;
                ranroutine = false;
                reticle.enabled = true;
                playerrender.enabled = true;
                playercollider.enabled = true;
                rotationTrackRenderer.enabled = true;
                rotationTrackCollider.enabled = true;
                lookingatConsole = false;
                lookingatEngine = false;
                engineType = "";
                ui.rodsTutorial.gameObject.SetActive(false);
                ui.consoleTutorial.gameObject.SetActive(false);
                ui.valvesTutorial.gameObject.SetActive(false);
                MoveCamera();
                triggerarea.SetActive(true);
            }
        }


    }

    void HandleClick()
    {


        //shoots a ray from the camera to the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            currentTag = hit.collider.gameObject.tag;

            //checks if the clicked object has either of the correct tags
            if (currentTag == "Console" || currentTag == "Engine")
            {
                triggerarea = hit.collider.gameObject;
                area = triggerarea.GetComponent<CameraTriggerArea>();
                cameraOffset = area.triggerCameraOffset;
                cameraRotation = area.triggerCameraRotation;
                currentTarget = hit.transform;
                isLocked = true;
                if(currentTag == "Console")
                {
                    lookingatConsole = true;
                    if (ui.enableTutorials && !consoleTutorialHidden && lookingatConsole)
                    {
                        ui.consoleTutorial.gameObject.SetActive(true);
                        /*
                        if (!altTextDisplayed)
                        {
                            ui.consoleTutorial.gameObject.SetActive(true);
                            ui.consoleTutorial.text = "*Press W and S to move left \r\n  lever up or down\r\n*Press Up and Down arrow to \r\n  move right lever up or down\r\n*Press T to turn on engine\r\n*Press R to use Sonar\r\n*Press H to hide Tutorial\r\n*Press M for more info\r\n";
                        }
                        else
                        {
                            ui.consoleTutorial.gameObject.SetActive(true);
                            ui.consoleTutorial.text = "*Crashing into walls will lead \r\n  enemies to you.\r\n*Using the Sonar will reveal \r\n  nearby enemies, but will also \r\n  alert them.\r\n*If your engine breaks enemies\r\n  around you will be alerted and \r\n  you must fix it\r\n  or you will be unable to move.";
                        }
                        */
                    }
                   
                }
                else if(currentTag == "Engine")
                {
                    lookingatEngine = true;
                    engineType = area.engineInteractableType;
                    if (ui.enableTutorials && lookingatEngine)
                    {
                        if(engineType == "Rods")
                        {
                            if (!rodTutorialHidden)
                            {
                                ui.rodsTutorial.gameObject.SetActive(!rodTutorialHidden);
                                //ui.rodsTutorial.text = "*Click and drag on the top of the \r\n  rods to move them up or down.\r\n*Then you can click the \"check\"\r\n  button to see if you have the correct rods down.\r\n*Green = Correct\r\n*Red = Wrong\r\n*Press H to hide this text.";
                            }
                            
                        }
                        else if(engineType == "Valves")
                        {
                            if (!valveTutorialHidden)
                            {
                                ui.valvesTutorial.gameObject.SetActive(!valveTutorialHidden);
                                //ui.valvesTutorial.text = "*Click and drag on valve \r\n  to move it.\r\n*See gauge on left to see \r\n selected value.\r\n*Values: 0, 50, 100, 150,\r\n 200, 250, 300\r\n*Press H to hide this text.\r\n";
                            }
                           
                        }


                    }
                }
                if (!storedPos)
                {
                    originalPosition = transform.position;
                    originalRotation = transform.rotation;
                    storedPos = true;
                    MoveCamera();
                }

            }
        }
    }

    void MoveCamera()
    {
        if (isLocked && currentTarget != null)
        {
            if(!ranroutine)
            {
                StartCoroutine(MoveAndLookDownRoutine());
            }

        }
        else if (returnPos)
        {
            transform.position = originalPosition;
            transform.rotation = originalRotation;

            returnPos = false;
            storedPos = false;

        }
        
    }

    IEnumerator MoveAndLookDownRoutine()
    {
        reticle.enabled = false;
        playerrender.enabled = false;
        playercollider.enabled = false;
        rotationTrackRenderer.enabled = false;
        rotationTrackCollider.enabled = false;
        /*
        if (cameraDown)
        {
            Quaternion targetRotation = Quaternion.Euler(cameraRotation);

            while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
            {
                //rotates camera to look at target
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * transitionSpeed);
                yield return null;
            }

            transform.rotation = targetRotation;

        }
        */
        if (currentTag == "Console" || currentTag == "Engine")
        {
            
            Vector3 targetPosition = currentTarget.position + cameraOffset;
            Quaternion targetRotation = Quaternion.Euler(cameraRotation);

            //continues until position and rotation are close enough to the target
            while (Vector3.Distance(transform.position, targetPosition) > 0.01f || Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
            {
                //moves camera towards target position
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * transitionSpeed);
                    //rotates camera to look at target
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * transitionSpeed);


                //waits until the next frame
                yield return null;
            }

            //snaps exactly to final values to prevent floating point drift(prevents visual jitter or choppy movement)
            transform.position = targetPosition;

            transform.rotation = targetRotation;
        }



        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ranroutine = true;
        cameraRotation = new Vector3(0f, 0f, 0f);
        triggerarea.SetActive(false);

    }

    public void OnHideTutorial(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (ui.enableTutorials)
            {
                if (lookingatConsole)
                {
                    consoleTutorialHidden = !consoleTutorialHidden;
                    ui.consoleTutorial.gameObject.SetActive(!consoleTutorialHidden);
                    
                }
                else if (lookingatEngine)
                {
                    if(engineType == "Rods")
                    {
                        rodTutorialHidden = !rodTutorialHidden;
                        ui.rodsTutorial.gameObject.SetActive(!rodTutorialHidden);
                    }
                    else if(engineType == "Valves")
                    {
                        valveTutorialHidden = !valveTutorialHidden;
                        ui.valvesTutorial.gameObject.SetActive(!valveTutorialHidden);
                    }

                }
                else
                {
                    Debug.Log("can't hide text enable tutorials is " + ui.enableTutorials + " looking at console is " + lookingatConsole + " looking at engine is " + lookingatEngine + " engine type is " + engineType + " consoletutorialhidden is " + consoleTutorialHidden + " rod tutorial hidden is " + rodTutorialHidden + " value tutorial hiiden is " + valveTutorialHidden);
                }

            }
            
        }
    }

    public void OnMoreInfoTutorial(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (ui.enableTutorials && lookingatConsole && !consoleTutorialHidden)
            {
                altTextDisplayed = !altTextDisplayed;
                if (altTextDisplayed)
                {
                    ui.consoleTutorial.text = "*Crashing into walls will lead \r\n  enemies to you.\r\n*Using the Sonar will reveal \r\n  nearby enemies, but will also \r\n  alert them.\r\n*If your engine breaks enemies\r\n  around you will be alerted and \r\n  you must fix it\r\n  or you will be unable to move.";
                    
                }
                else if (!altTextDisplayed)
                {
                    ui.consoleTutorial.text = "*Press W and S to move left \r\n  lever up or down\r\n*Press Up and Down arrow to \r\n  move right lever up or down\r\n*Press T to turn on engine\r\n*Press R to use Sonar\r\n*Press H to hide Tutorial\r\n*Press M for more info\r\n";

                }

            }
            else
            {
                Debug.Log("can't display alt text enable tutorials is " + ui.enableTutorials + " looking at console is " + lookingatConsole + " console tutorial hidden is " + consoleTutorialHidden);
            }

        }
    }


}