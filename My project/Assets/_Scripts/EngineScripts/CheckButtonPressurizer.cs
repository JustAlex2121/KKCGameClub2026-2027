using UnityEngine;
using System.Collections;

public class CheckButtonPressurizer : MonoBehaviour
{
    public GaugeScript pressuregauge;
    private float correctValuePressure;
    private float lastPressureValue;
    [HideInInspector]public bool pressureFixed;

    //lights that will tell the player if they have the lever in the right position
    public GameObject lightpressure;

    // Reference to the main engine script
    private EngineControlScript enginecontrol;

    [Header("Turn on if you want the dials to always require a different value each time")]
    public bool alwaysChange;

    private int minGaugeValuePressure;


    [Header("How many values can the pressure gauge select(put 1 higher than the amount of options(Ex: if there are 9 values put 10))")]
    [SerializeField] private int maxGaugeValuePressure;



    private void Start()
    {
        enginecontrol = Object.FindFirstObjectByType<EngineControlScript>();
        correctValuePressure = 0f;
        pressureFixed = false;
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

        if (pressuregauge.selectedValue == correctValuePressure)
        {
            if (!pressureFixed)
            {
                lightpressure.GetComponent<MeshRenderer>().material = enginecontrol.correct;
                pressureFixed = true;
            }
        }
        else
        {
            if (pressureFixed)
            {
                lightpressure.GetComponent<MeshRenderer>().material = enginecontrol.wrong;
                pressureFixed = false;
            }
        }

        if (pressureFixed)
        {
            enginecontrol.CheckEngineStatus();
            Debug.Log("pressure value okay");
        }
    }

    public void ChangeValue()
    {
        pressureFixed = false;
        lastPressureValue = correctValuePressure;
        //random.range is inclusive for min number but exclusive for max number(meaning the min number is a possible output, but the max number is one number greater than the highest possible output)
        int PressureValue = Random.Range(0, maxGaugeValuePressure);

        correctValuePressure = pressuregauge.gaugeValues[PressureValue];
        Debug.Log("the correct pressure value is " + correctValuePressure);

        if (alwaysChange)
        {
            if (lastPressureValue == correctValuePressure)
            {
                StartCoroutine(RandomizePressureValue());
            }

        }
        pressureFixed = false;



    }
    private IEnumerator RandomizePressureValue()
    {
        int PressureValue;
        while (lastPressureValue == correctValuePressure)
        {
            PressureValue = Random.Range(0, maxGaugeValuePressure);

            correctValuePressure = pressuregauge.gaugeValues[PressureValue];

        }
        Debug.Log("The rerolled correct pressure value is " + correctValuePressure);
        yield break;
    }
}
