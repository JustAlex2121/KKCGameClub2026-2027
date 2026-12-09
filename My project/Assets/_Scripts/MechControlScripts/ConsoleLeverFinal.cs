using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ConsoleLeverFinal : MonoBehaviour
{
    public float minLocalX = -5f;
    public float maxLocalX = 5f;
    public float midLocalX = 0f;

    public float minLocalY = -1f;
    public float maxLocalY = 1f;
    public float midLocalY = 0f;

    private float clampedX;
    private float clampedY;

    private Camera mainCamera;
    private CameraController camcontrol;
    private Vector3 dragOffset;
    private Plane movementPlane;
    private Transform parentTransform;

    private bool rotatemech;
    private bool movemech;

    public bool isleftLever;


    [HideInInspector] public Vector3 origleverPosition;

    public bool isUp;
    public bool isNeutral;
    [SerializeField] private OnOffButton OnOff;


    void Start()
    {
        isNeutral = true;
        origleverPosition = transform.localPosition;
        mainCamera = Camera.main;
        camcontrol = mainCamera.GetComponent<CameraController>();
        //grabs the transform of the parent of the object this script is attached to
        parentTransform = transform.parent;
    }


    void OnMouseDown()
    {


        //creates a horizontal plane at the object's current height
        movementPlane = new Plane(Vector3.forward, transform.position);

        //finds the exact hit point of the mouse on that plane
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (movementPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPos = ray.GetPoint(distance);

            //calculates offset so the object doesnt snap its center to the mouse
            dragOffset = transform.position - mouseWorldPos;
        }


    }



    void OnMouseUp()
    {

        origleverPosition.x = GetClosestNumber(transform.localPosition.x, new float[] { maxLocalX, minLocalX, midLocalX });
        //origleverPosition.y = GetClosestNumber(transform.localPosition.y, new float[] { maxLocalY, minLocalY, midLocalY });

        if (origleverPosition.x == minLocalX)
        {
            isUp = true;
            isNeutral = false;
            origleverPosition.y = maxLocalY;
        }
        else if (origleverPosition.x == maxLocalX)
        {
            isUp = false;
            isNeutral = false;
            origleverPosition.y = minLocalY;
        }
        else if (origleverPosition.x == midLocalX)
        {
            isUp = false;
            isNeutral = true;
            origleverPosition.y = midLocalY;
        }

        //moves lever back to starting position when the player lets go of the mouse button
        transform.localPosition = origleverPosition;

    }

    public void EngineOffBehavior()
    {
        origleverPosition.x = midLocalX;
        origleverPosition.y = midLocalY;
        isUp = false;
        isNeutral = true;
        transform.localPosition = origleverPosition;
    }


    public float GetClosestNumber(float target, float[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
        {
            Debug.LogWarning("Number array is empty!");
            return target;
        }

        float closest = numbers[0];
        float smallestDifference = Mathf.Abs(target - closest);

        for (int i = 1; i < numbers.Length; i++)
        {
            float currentDifference = Mathf.Abs(target - numbers[i]);

            if (currentDifference < smallestDifference)
            {
                smallestDifference = currentDifference;
                closest = numbers[i];
            }
        }

        return closest;
    }



    void OnMouseDrag()
    {
        if (OnOff.isOn)
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (movementPlane.Raycast(ray, out float distance))
            {
                Vector3 targetWorldPos = ray.GetPoint(distance) + dragOffset;
                Vector3 targetLocalPos;

                //converts target position from world space to local space(solved a problem where using world space would make the lever move to different coordinates when interacted with)
                if (parentTransform != null)
                {
                    targetLocalPos = parentTransform.InverseTransformPoint(targetWorldPos);
                }
                else
                {
                    //if there's no parent then local space equals world space
                    targetLocalPos = targetWorldPos;
                }

                //clamps the local coordinates
                clampedX = Mathf.Clamp(targetLocalPos.x, minLocalX, maxLocalX);


                //Sorry if this explaination is hard to understand :( 
                //returns a value between 0 and 1. 1st number being the smaller number, 2nd number being the higher number, and the 3rd number is the one being compared. The output is how far between the 3rd number is to the other numbers. ex: Mathf.InverseLerp(0, 100, 50) returns .5 because it's 50% of the way from the first number to the second, and Mathf.InverseLerp(0, 100, 10) returns .1 because it's 10% of the way from the first number to the second.
                float normalizedX = Mathf.InverseLerp(maxLocalX, minLocalX, clampedX);

                //Equation to get a value between the minLocalY and the maxLocalY that is the same % between the two as the clampedX is between the maxlocalX and minLocalX. So if the clampedX is 50% between the maxlocalX and minLocalX and the normalizedX is .5 then this equation will return the halfway point between the minLocalY and the maxLocalY
                float newY = minLocalY + (maxLocalY - minLocalY) * normalizedX;


                //applies clamped local position back to the object
                transform.localPosition = new Vector3(clampedX, newY, origleverPosition.z);
            }
        }


    }


    public void OnMoveLeftLeverUp(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (isleftLever && OnOff.isOn)
            {
                if (camcontrol.lookingatConsole && !isUp)
                {
                    if (isNeutral)
                    {
                        isNeutral = false;
                        isUp = true;
                        origleverPosition.x = minLocalX;
                        origleverPosition.y = maxLocalY;

                    }
                    else if (!isNeutral)
                    {
                        isUp = false;
                        isNeutral = true;
                        origleverPosition.x = midLocalX;
                        origleverPosition.y = midLocalY;
                    }
                    transform.localPosition = origleverPosition;
                }
            }
        }


    }

    public void OnMoveLeftLeverDown(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (isleftLever && OnOff.isOn)
            {
                if (camcontrol.lookingatConsole && (isNeutral || isUp))
                {

                    if (isUp)
                    {
                        isUp = false;
                        isNeutral = true;
                        origleverPosition.x = midLocalX;
                        origleverPosition.y = midLocalY;

                    }
                    else if (isNeutral)
                    {
                        isUp = false;
                        isNeutral = false;
                        origleverPosition.x = maxLocalX;
                        origleverPosition.y = minLocalY;
                    }
                    //HandleMovement();
                    transform.localPosition = origleverPosition;
                }
            }
        }


    }

    public void OnMoveRightLeverUp(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!isleftLever && OnOff.isOn)
            {

                if (camcontrol.lookingatConsole && !isUp)
                {
                    if (isNeutral)
                    {
                        isNeutral = false;
                        isUp = true;

                        origleverPosition.x = minLocalX;
                        origleverPosition.y = maxLocalY;

                    }
                    else if (!isNeutral)
                    {
                        isUp = false;
                        isNeutral = true;
                        origleverPosition.x = midLocalX;
                        origleverPosition.y = midLocalY;
                    }
                    transform.localPosition = origleverPosition;
                }
            }
        }


    }

    public void OnMoveRightLeverDown(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!isleftLever && OnOff.isOn)
            {
                if (camcontrol.lookingatConsole && (isNeutral || isUp))
                {

                    if (isUp)
                    {
                        isUp = false;
                        isNeutral = true;
                        origleverPosition.x = midLocalX;
                        origleverPosition.y = midLocalY;

                    }
                    else if (isNeutral)
                    {
                        isUp = false;
                        isNeutral = false;

                        origleverPosition.x = maxLocalX;
                        origleverPosition.y = minLocalY;
                    }
                    //HandleMovement();
                    transform.localPosition = origleverPosition;
                }
            }
        }


    }
}
