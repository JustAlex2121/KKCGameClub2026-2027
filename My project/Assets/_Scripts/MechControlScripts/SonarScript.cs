using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class SonarScript : MonoBehaviour
{
    public float detectionRadius = 5f;
    private float visibleTime = 5f;


    [Header("Put half of what you want")]
    [SerializeField]private float aggressionIncrease;
    [SerializeField]private SonarButton buttonSonar;
    [SerializeField] private EngineControlScript engine;
    [SerializeField] private OnOffButton ignition;
    


    public void FindObjectsInRange(float time)
    {

        visibleTime = time;

        if (!buttonSonar.sonarStarted)
        {
            buttonSonar.sonarStarted = true;
            Collider[] hitColliders = GetEnemyColliders();



            StartCoroutine(RevealEnemies(GetObjectsInRangeSorted(hitColliders)));
        }
            
    }

    public Collider[] GetEnemyColliders()
    {
        //gets all colliders within the sphere
        Collider[] allColliders = Physics.OverlapSphere(transform.position, detectionRadius);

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



    IEnumerator RevealEnemies(Collider[] colliders)
    {
        foreach (Collider hitCollider in colliders)
        {
 
            AggressionMeter meter = hitCollider.gameObject.GetComponent<AggressionMeter>();
            if (meter != null)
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
            yield return new WaitForSeconds(.2f);

        }

        yield return new WaitForSeconds(visibleTime);

        foreach (Collider hitCollider in colliders)
        {
             GameObject targetEnemy = hitCollider.gameObject;
             MeshRenderer targetrenderer = targetEnemy.GetComponent<MeshRenderer>();
            targetrenderer.enabled = false;
            yield return new WaitForSeconds(.2f);

        }

        buttonSonar.sonarStarted = false;
        if (!engine.engineoverheated)
        {
            if (ignition.isOn)
            {
                buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.canUseMaterial;
            }
            else
            {
                buttonSonar.gameObject.GetComponent<MeshRenderer>().material = buttonSonar.controlOffMaterial;
            }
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
