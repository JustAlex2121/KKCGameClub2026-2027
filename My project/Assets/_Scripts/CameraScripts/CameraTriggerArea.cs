using UnityEngine;

public class CameraTriggerArea : MonoBehaviour
{
    public Vector3 triggerCameraOffset;
    public Vector3 triggerCameraRotation;

    [Header("Either Rods or Valves")]
    public string engineInteractableType;

}
