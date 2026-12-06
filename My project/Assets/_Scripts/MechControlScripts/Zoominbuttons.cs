using UnityEngine;

public class Zoominbuttons : MonoBehaviour
{
    public bool isPlusButton;
    public bool isMinusButton;

    [SerializeField] private Camera mapcamera;


    [SerializeField] private static int currentFOV;

    [Header("Lower values zoom in further(Base values are 46 and 56)(min value should be larger)")]
    [Range(26, 66)] public int maxZoomValue;
    [Range(28, 86)] public int minZoomValue;
   

    private void Start()
    {
        currentFOV = maxZoomValue;
        mapcamera.fieldOfView = currentFOV;
    }
  
    private void OnMouseDown()
    {
        if (isPlusButton)
        {
            Debug.Log("plus button pressed");
            if (currentFOV > maxZoomValue)
            {
                currentFOV -= 2;
                mapcamera.fieldOfView = currentFOV;
            }
        }
        else if (isMinusButton)
        {
            Debug.Log("minus button pressed");
            if (currentFOV < minZoomValue)
            {
                currentFOV += 2;
                mapcamera.fieldOfView = currentFOV;
            }
        }
        else
        {
            Debug.Log("Assign a button type to use");

        }
    }
}
