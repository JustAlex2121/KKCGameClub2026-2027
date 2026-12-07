using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class SonarScript : MonoBehaviour
{
    public float detectionRadius = 5f;
    private float visibleTime = 5f;


    private bool sonarStarted;
    [Header("Put half of what you want")]
    [SerializeField]private float aggressionIncrease;
    [SerializeField]private SonarButton buttonSonar;
    [SerializeField] private EngineControlScript engine;
    

    void Start()
    {
        sonarStarted = false;
    }


    public void FindObjectsInRange(float time)
    {

        visibleTime = time;

        if (!sonarStarted)
        {
            sonarStarted = true;
            //gets all colliders within the radius
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRadius);
            

            StartCoroutine(RevealEnemies(GetObjectsInRangeSorted(hitColliders)));
        }
            
    }



    IEnumerator RevealEnemies(Collider[] colliders)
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
                if(meter != null)
                {
                    meter.aggression += aggressionIncrease;
                }
                else
                {
                    Debug.Log("enemy does not have Aggression Meter Script!!!!");
                }

                GameObject targetEnemy = hitCollider.gameObject;
                MeshRenderer targetrenderer = targetEnemy.GetComponent<MeshRenderer>();
                targetrenderer.enabled = true;
                //Debug.Log("Found object: " + targetEnemy.name);

            }


            yield return new WaitForSeconds(.2f);

        }

        yield return new WaitForSeconds(visibleTime);

        foreach (Collider hitCollider in colliders)
        {
            //ignores gameobjects with the "Environment" and "Mech" tag
            if (hitCollider.gameObject.CompareTag("Environment") || hitCollider.gameObject.CompareTag("Mech"))
            {
                continue;
            }

            if (hitCollider.gameObject.CompareTag("Enemy"))
            {
                GameObject targetEnemy = hitCollider.gameObject;
                MeshRenderer targetrenderer = targetEnemy.GetComponent<MeshRenderer>();
                targetrenderer.enabled = false;
            }
            
            yield return new WaitForSeconds(.2f);

        }

        sonarStarted = false;
        if (!engine.engineoverheated)
        {
            buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.canUseMaterial;
        }
        else
        {
            buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.controlOffMaterial;
        }

        yield break;
    }

    public Collider[] GetObjectsInRangeSorted(Collider[] Colliders)
    {
        //orders colliders by squared distance and return as an array sorted by distance
        return Colliders.OrderBy(col => (col.transform.position - transform.position).sqrMagnitude).ToArray();
    }


    //visualizes the detection radius in the scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
