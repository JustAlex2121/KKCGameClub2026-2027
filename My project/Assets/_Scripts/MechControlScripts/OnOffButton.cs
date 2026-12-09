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
    private bool isMoving;

    [SerializeField] private Rigidbody mechrb;
    [Header("How much the mech moving increases enemy aggression per second(put half of what you want)")]
    [SerializeField] private float moveEnemyAggressionIncrease;
    [SerializeField] private float noiseDistance;
    [SerializeField] private bool showDistance;
    private bool ranAlready;


    
    //bool to check if the position of the levers has reset after the engine overheated
    //did it this way so that a bunch of code isn't running every frame if the controls are off or the engine is overheated
    private bool hasReset;


    private void Start()
    {
        isOn = false;
        hasReset = false;
        isMoving = false;
        ranAlready = false;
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
                isMoving = true;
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
                isMoving = true;
            }



            //turning
            if (rightLever.isUp && (!leftLever.isUp && !leftLever.isNeutral))
            {
                isMoving = false;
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
                isMoving = false;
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
                isMoving = false;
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
                isMoving = false;
                hasReset = true;
            }
        }

        if (isMoving && !ranAlready)
        {

            AlertEnemies();
            ranAlready = true;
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
                isMoving = false;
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
                isMoving = false;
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

    public void AlertEnemies()
    {


        StartCoroutine(MakeNoise(GetEnemyColliders()));


    }

    IEnumerator MakeNoise(Collider[] colliders)
    {
        foreach (Collider hitCollider in colliders)
        {

                AggressionMeter meter = hitCollider.gameObject.GetComponent<AggressionMeter>();
                if (meter != null)
                {
                    StartCoroutine(IncreaseAggression(meter));
                }
                else
                {
                    Debug.Log("enemy does not have Aggression Meter Script!!!!");
                }
            

        }
        yield break;
    }

    IEnumerator IncreaseAggression(AggressionMeter meter)
    {

            meter.aggression += moveEnemyAggressionIncrease;
            yield return new WaitForSeconds(1f);
            //Debug.Log("aggression for " + meter.gameObject.name + " increased by " + moveEnemyAggressionIncrease);
        ranAlready = false;
        yield break;
    }

    public Collider[] GetEnemyColliders()
    {
        //gets all colliders within the sphere
        Collider[] allColliders = Physics.OverlapSphere(mechrb.gameObject.transform.position, noiseDistance);

        //filters the colliders by tag
        List<Collider> taggedColliders = new List<Collider>();
        foreach (Collider col in allColliders)
        {
            if (col.CompareTag("Enemy"))
            {
                taggedColliders.Add(col);
            }
        }

        //converts the list back to an array
        return taggedColliders.ToArray();
    }

    //visualizes the detection radius in the scene view
    void OnDrawGizmosSelected()
    {
        if (showDistance)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(mechrb.gameObject.transform.position, noiseDistance);
        }

    }
}
