using UnityEngine;
using System.Collections;

public class CheckButtonCondenser : MonoBehaviour
{
    public GaugeScript condensergauge;
    private float correctValueCondenser;
    private float lastCondenserValue;
    [HideInInspector]public bool condenserFixed;

    //lights that will tell the player if they have the lever in the right position
    public GameObject lightCondenser;

    // Reference to the main engine script
    private EngineControlScript enginecontrol;

    [Header("Turn on if you want the dials to always require a different value each time")]
    public bool alwaysChange;


    private int minGaugeValueCondenser;


    [Header("How many values can the pressure gauge select(put 1 higher than the amount of options(Ex: if there are 9 values put 10))")]
    [SerializeField] private int maxGaugeValueCondenser;



    private void Start()
    {
        enginecontrol = Object.FindFirstObjectByType<EngineControlScript>();
        correctValueCondenser = 0f;
        condenserFixed = false;
        ChangeValue();
    }

    private void OnMouseDown()
    {
        if (enginecontrol.engineoverheated && !enginecontrol.enginedialsokay)
        {
            CheckEngine();
        }
    }


    private void CheckEngine()
    {
        if (condensergauge.selectedValue == correctValueCondenser)
        {
            if (!condenserFixed)
            {
                lightCondenser.GetComponent<MeshRenderer>().material = enginecontrol.correct;
                condenserFixed = true;
            }
        }
        else
        {
            if (condenserFixed)
            {
                lightCondenser.GetComponent<MeshRenderer>().material = enginecontrol.wrong;
                condenserFixed = false;
            }
        }

        if (condenserFixed)
        {
            enginecontrol.CheckEngineStatus(); 
            Debug.Log("Condenser Value okay");
        }
    }

    public void ChangeValue()
    {
        condenserFixed = false;
        lastCondenserValue = correctValueCondenser;
        //random.range is inclusive for min number but exclusive for max number(meaning the min number is a possible output, but the max number is one number greater than the highest possible output)
        int CoolantValue = Random.Range(0, maxGaugeValueCondenser);

        correctValueCondenser = condensergauge.gaugeValues[CoolantValue];
        Debug.Log("the correct coolant value is " + correctValueCondenser);

        if (alwaysChange)
        {
            if (lastCondenserValue == correctValueCondenser)
            {
                StartCoroutine(RandomizeCoolantValue());
            }

        }
        condenserFixed = false;



    }

    private IEnumerator RandomizeCoolantValue()
    {
        int CoolantValue;
        while (lastCondenserValue == correctValueCondenser)
        {
            CoolantValue = Random.Range(0, maxGaugeValueCondenser);

            correctValueCondenser = condensergauge.gaugeValues[CoolantValue];
        }
        Debug.Log("the rerolled correct coolant value is " + correctValueCondenser);
        yield break;

    }

  
}
