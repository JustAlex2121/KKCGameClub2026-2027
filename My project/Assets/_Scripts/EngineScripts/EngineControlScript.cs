using UnityEngine;
using System.Collections;

public class EngineControlScript : MonoBehaviour
{

    public bool engineoverheated;
    [Header("How much the engine breaking increases enemy aggression per second(put half of what you want)")]
    [SerializeField]private float enemyAggressionIncrease;

    [Header("How far the sound of the engine breaking reaches")]
    [SerializeField] private float noiseRange;
    [SerializeField] private bool displayNoiseRange;

    [Header("The transform of the mech on the map")]
    [SerializeField] private Transform mechTransform;

    [Header("How long before the engine breaks")]
    public float enginetimer;

    [Header("Balues storing if the rods are up or down(on or off)")]
    public bool enginerod1on;
    public bool enginerod2on;
    public bool enginerod3on;
    public bool enginerod4on;
    [Header("Enable to require at least one rod to be active")]
    public bool requireonerod;

    [Header("The colliders for the movable part of the engine")]
    public Collider rod1levercollider;
    public Collider rod2levercollider;
    public Collider rod3levercollider;
    public Collider rod4levercollider;
    public Collider condenserdialcollider;
    public Collider pressuredialcollider;


    [Header("Whether or not the parts of the engine are fixed(condenser and pressurizer are grouped).")]
    public bool reactorrodsokay;
    public bool enginedialsokay;

    [Header("references to other scripts")]
    private CheckButtonLever button;
    [SerializeField] private CheckButtonCondenser dialCondenser;
    [SerializeField] private CheckButtonPressurizer dialPressurizer;
    [SerializeField] private OnOffButton buttonPower;
    [SerializeField] private SonarButton buttonSonar;

    [Header("Materials for the engine lights")]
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
        if (dialCondenser.condenserFixed)
        {
            condenserdialcollider.enabled = false;
        }
        if (dialPressurizer.pressureFixed)
        {
            pressuredialcollider.enabled = false;
        }
        if(dialCondenser.condenserFixed && dialPressurizer.pressureFixed)
        {
            enginedialsokay = true;
        }

        if(reactorrodsokay && enginedialsokay)
        {
            engineoverheated = false;
            buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.canUseMaterial;
            buttonPower.gameObject.GetComponent<MeshRenderer>().material = buttonPower.offMaterial;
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
        engineoverheated = true;
        AlertEnemies();
        reactorrodsokay = false;
        enginedialsokay = false;
        Debug.Log("engine overheated");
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
        buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.controlOffMaterial;
        buttonPower.gameObject.GetComponent<MeshRenderer>().material = buttonPower.brokenMaterial;
        dialCondenser.lightCondenser.GetComponent<MeshRenderer>().material = wrong;
        dialPressurizer.lightpressure.GetComponent<MeshRenderer>().material = wrong;
        buttonPower.isOn = false;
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
        Debug.Log("began making noise(broken Engine");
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
                    StartCoroutine(IncreaseAggression(meter));
                }
                else
                {
                    Debug.Log("enemy does not have Aggression Meter Script!!!!");
                }
            }

        }
        yield break;
    }

    IEnumerator IncreaseAggression(AggressionMeter meter)
    {
        while (engineoverheated)
        {
            meter.aggression += enemyAggressionIncrease;
            yield return new WaitForSeconds(1f);
            Debug.Log("aggression for " + meter.gameObject.name + " increased by " + enemyAggressionIncrease);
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
