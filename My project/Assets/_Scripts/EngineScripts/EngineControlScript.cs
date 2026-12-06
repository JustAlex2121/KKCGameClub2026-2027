using UnityEngine;
using System.Collections;

public class EngineControlScript : MonoBehaviour
{

    public bool engineoverheated;
    [Header("How much the engine breaking increases enemy aggression(put half of what you want)")]
    [SerializeField]private float enemyAggressionIncrease;

    [Header("How far the sound of the engine breaking reaches")]
    [SerializeField] private float noiseRange;
    [SerializeField] private bool displayNoiseRange;

    [Header("The transform of the mech on the map")]
    [SerializeField] private Transform mechTransform;

    [Header("How long before the engine breaks")]
    public float enginetimer;

    //value storing if the rods are up or down(on or off)
    public bool enginerod1on;
    public bool enginerod2on;
    public bool enginerod3on;
    public bool enginerod4on;
    [Header("Enable to require at least one rod to be active")]
    public bool requireonerod;

    //tried to use if statement in the onmousedown in the enginelever script to check if the rods in the engine were fine and if they were restrict movement, but that didn't work(couldn't figure out why)
    [Header("The colliders for the movable part of the engine")]
    public Collider rod1levercollider;
    public Collider rod2levercollider;
    public Collider rod3levercollider;
    public Collider rod4levercollider;
    public Collider condenserdialcollider;
    public Collider pressuredialcollider;

    //value for checking if the rods have already been put into the right position(not useful currently will be later when the rest of the engine stuff is implimented)
    public bool reactorrodsokay;
    public bool enginedialsokay;


    //reference to other scripts
    private CheckButtonLever button;
    [SerializeField] private CheckButtonCondenser dialCondenser;
    [SerializeField] private CheckButtonPressurizer dialPressurizer;
    [SerializeField] private OnOffButton powerbutton;

    //materials for the lights
    public Material correct;
    public Material wrong;


    private void Start()
    {
        button = Object.FindFirstObjectByType<CheckButtonLever>();

        rod1levercollider.enabled = false;
        rod2levercollider.enabled = false;
        rod3levercollider.enabled = false;
        rod4levercollider.enabled = false;
        condenserdialcollider.enabled = false;
        pressuredialcollider.enabled = false;

        reactorrodsokay = true;
        enginedialsokay = true;

        enginerod1on = false;
        enginerod2on = false;
        enginerod3on = false;
        enginerod4on = false;
    }

    public void CheckEngineStatus()
    {
        if(dialCondenser.condenserFixed && dialPressurizer.pressureFixed)
        {
            enginedialsokay = true;
            condenserdialcollider.enabled = false;
            pressuredialcollider.enabled = false;
        }

        if(reactorrodsokay && enginedialsokay)
        {
            engineoverheated = false;
            StartCoroutine(EngineTimer());
        }
    }

    public IEnumerator EngineTimer()
    {
        Debug.Log("engine timer started");
        float ElapsedTime = 0;

        while (ElapsedTime < enginetimer)
        {
            ElapsedTime += Time.deltaTime;
            yield return null;
        }

        AlertEnemies();
        reactorrodsokay = false;
        enginedialsokay = false;
        Debug.Log("engine overheated");
        engineoverheated = true;
        rod1levercollider.enabled = true;
        rod2levercollider.enabled = true;
        rod3levercollider.enabled = true;
        rod4levercollider.enabled = true;
        condenserdialcollider.enabled = true;
        pressuredialcollider.enabled = true;
        button.ChangeRods();
        dialCondenser.ChangeValue();
        dialPressurizer.ChangeValue();
        button.rodlight1.GetComponent<MeshRenderer>().material = wrong;
        button.rodlight2.GetComponent<MeshRenderer>().material = wrong;
        button.rodlight3.GetComponent<MeshRenderer>().material = wrong;
        button.rodlight4.GetComponent<MeshRenderer>().material = wrong;
        dialCondenser.lightCondenser.GetComponent<MeshRenderer>().material = wrong;
        dialPressurizer.lightpressure.GetComponent<MeshRenderer>().material = wrong;
        powerbutton.isOn = false;
        yield break;
    }

    public void AlertEnemies()
    {
            //gets all colliders within the radius
            Collider[] hitColliders = Physics.OverlapSphere(mechTransform.position, noiseRange);


            StartCoroutine(MakeNoise(hitColliders));
        

    }

    IEnumerator MakeNoise(Collider[] colliders)
    {
        foreach (Collider hitCollider in colliders)
        {
            //ignores gameobjects with the "Environment" and "Mech" tag
            if (hitCollider.gameObject.CompareTag("Environment") || hitCollider.gameObject.CompareTag("Mech"))
            {
                continue;
            }

            if (hitCollider.gameObject.CompareTag("Enemy"))
            {
                AggressionMeter meter = hitCollider.gameObject.GetComponent<AggressionMeter>();
                if (meter != null)
                {
                    meter.aggression += enemyAggressionIncrease;
                }
                else
                {
                    Debug.Log("enemy does not have Aggression Meter Script!!!!");
                }
            }

        }
        yield break;
    }

    //visualizes the detection radius in the scene view
    void OnDrawGizmosSelected()
    {
        if (displayNoiseRange)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(mechTransform.position, noiseRange);
        }

    }

}
