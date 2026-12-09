using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class OnOffButton : MonoBehaviour
{

    //[SerializeField]private ConsoleLevernew leftLever;
    //[SerializeField] private ConsoleLevernew rightLever;

    [SerializeField] private ConsoleLeverFinal leftLever;
    [SerializeField] private ConsoleLeverFinal rightLever;
    [SerializeField] private EngineControlScript engine;
    [SerializeField] private SonarButton buttonSonar;

    public bool isOn = false;
    private Camera maincam;
    private CameraController camcontrol;
    public Material onMaterial;
    public Material brokenMaterial;
    public Material offMaterial;




    //mech movement variables
    public float mechspeedmultiplier;

    public float turnspeed;
    private float finalturnspeed;
    [SerializeField] private Rigidbody mechrb;

    
    //bool to check if the position of the levers has reset after the engine overheated
    //did it this way so that a bunch of code isn't running every frame if the controls are off or the engine is overheated
    private bool hasReset;


    private void Start()
    {
        isOn = false;
        hasReset = false;
        maincam = Camera.main;
        camcontrol = maincam.GetComponent<CameraController>();
    }
    private void FixedUpdate()
    {
        if (isOn)
        {
            
            //forward and back movement
            if(leftLever.isUp && leftLever.isUp)
            {
                mechrb.angularVelocity = new Vector3(0, 0f, 0f);
                //allows the mech on the map to move on the X and Z axis
                mechrb.constraints &= ~RigidbodyConstraints.FreezePositionX;
                mechrb.constraints &= ~RigidbodyConstraints.FreezePositionZ;

                Vector3 localDirection = new Vector3(0f, 0f, 1f);
                Vector3 globalDirection = mechrb.rotation * localDirection;
                Vector3 targetVelocity = globalDirection * mechspeedmultiplier;
                mechrb.linearVelocity = targetVelocity;
            }
            else if((!leftLever.isUp && !leftLever.isNeutral) && (!rightLever.isUp && !rightLever.isNeutral))
            {
                mechrb.angularVelocity = new Vector3(0, 0f, 0f);
                //allows the mech on the map to move on the X and Z axis
                mechrb.constraints &= ~RigidbodyConstraints.FreezePositionX;
                mechrb.constraints &= ~RigidbodyConstraints.FreezePositionZ;

                Vector3 localDirection = new Vector3(0f, 0f, -1f);
                Vector3 globalDirection = mechrb.rotation * localDirection;
                Vector3 targetVelocity = globalDirection * mechspeedmultiplier;
                mechrb.linearVelocity = targetVelocity;
            }



            //turning
            if (rightLever.isUp && (!leftLever.isUp && !leftLever.isNeutral))
            {
                mechrb.linearVelocity = Vector3.zero;
                //allows for mech on map to rotate on the y axis
                mechrb.constraints &= ~RigidbodyConstraints.FreezeRotationY;


                finalturnspeed = turnspeed;

                if (finalturnspeed > 0)
                {
                    finalturnspeed *= -1;
                }
                mechrb.angularVelocity = new Vector3(0f, finalturnspeed, 0f);
            }
            else if((!rightLever.isUp && !rightLever.isNeutral) && leftLever.isUp)
            {
                mechrb.linearVelocity = Vector3.zero;
                //allows for mech on map to rotate on the y axis
                mechrb.constraints &= ~RigidbodyConstraints.FreezeRotationY;

                finalturnspeed = turnspeed;

                if (finalturnspeed < 0)
                {
                    finalturnspeed *= -1;
                }

                mechrb.angularVelocity = new Vector3(0f, finalturnspeed, 0f);
            }

            if (leftLever.isNeutral || rightLever.isNeutral)
            {

                //stops the mech on the map from being able to rotate on the y axis
                mechrb.constraints |= RigidbodyConstraints.FreezeRotationY;


                //stops the mech on the map from being able to move on the X and Y axis
                mechrb.constraints |= RigidbodyConstraints.FreezePositionX;
                mechrb.constraints |= RigidbodyConstraints.FreezePositionZ;

                //sets the mech's velocity to zero when either of the levers is neither up or down
                mechrb.linearVelocity = Vector3.zero;
                mechrb.angularVelocity = new Vector3(0, 0f, 0f);
            }   
        }
        else if (engine.engineoverheated)
        {
            if (hasReset == false)
            {
                //Debug.Log("Mech control off");
                leftLever.EngineOffBehavior();
                rightLever.EngineOffBehavior();
                //stops the mech on the map from being able to rotate on the y axis
                mechrb.constraints |= RigidbodyConstraints.FreezeRotationY;


                //stops the mech on the map from being able to move on the X and Y axis
                mechrb.constraints |= RigidbodyConstraints.FreezePositionX;
                mechrb.constraints |= RigidbodyConstraints.FreezePositionZ;

                //sets the mech's velocity to zero when either of the levers is neither up or down
                mechrb.linearVelocity = Vector3.zero;
                mechrb.angularVelocity = new Vector3(0, 0f, 0f);
                hasReset = true;
            }
        }
    }
    private void OnMouseDown()
    {
        if (camcontrol.lookingatConsole)
        {
            if (!engine.engineoverheated)
            {
                isOn = !isOn;
                hasReset = false;
            }


            if (isOn)
            {
                //Debug.Log("Mech control on");
                gameObject.GetComponent<MeshRenderer>().material = onMaterial;
                buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.canUseMaterial;
            }
            else
            {
                //Debug.Log("Mech control off");
                if (!engine.engineoverheated)
                {
                    gameObject.GetComponent<MeshRenderer>().material = offMaterial;
                }
                if (!buttonSonar.sonarStarted)
                {
                    buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.controlOffMaterial;
                }
                leftLever.EngineOffBehavior();
                rightLever.EngineOffBehavior();
                //stops the mech on the map from being able to rotate on the y axis
                mechrb.constraints |= RigidbodyConstraints.FreezeRotationY;


                //stops the mech on the map from being able to move on the X and Y axis
                mechrb.constraints |= RigidbodyConstraints.FreezePositionX;
                mechrb.constraints |= RigidbodyConstraints.FreezePositionZ;

                //sets the mech's velocity to zero when either of the levers is neither up or down
                mechrb.linearVelocity = Vector3.zero;
                mechrb.angularVelocity = new Vector3(0, 0f, 0f);
            }
        }
        
    }

    public void OnTurnOnEngine(InputAction.CallbackContext context)
    {
        if (camcontrol.lookingatConsole)
        {
            if (!engine.engineoverheated)
            {
                isOn = !isOn;
                hasReset = false;
            }


            if (isOn)
            {
               // Debug.Log("Mech control on");
                gameObject.GetComponent<MeshRenderer>().material = onMaterial;
                buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.canUseMaterial;
            }
            else
            {
                if (!engine.engineoverheated)
                {
                    gameObject.GetComponent<MeshRenderer>().material = offMaterial;
                }
                if (!buttonSonar.sonarStarted)
                {
                    buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.controlOffMaterial;
                }
                // Debug.Log("Mech control off");
                leftLever.EngineOffBehavior();
                rightLever.EngineOffBehavior();
                //stops the mech on the map from being able to rotate on the y axis
                mechrb.constraints |= RigidbodyConstraints.FreezeRotationY;


                //stops the mech on the map from being able to move on the X and Y axis
                mechrb.constraints |= RigidbodyConstraints.FreezePositionX;
                mechrb.constraints |= RigidbodyConstraints.FreezePositionZ;

                //sets the mech's velocity to zero when either of the levers is neither up or down
                mechrb.linearVelocity = Vector3.zero;
                mechrb.angularVelocity = new Vector3(0, 0f, 0f);
            }

        }

    }
}
