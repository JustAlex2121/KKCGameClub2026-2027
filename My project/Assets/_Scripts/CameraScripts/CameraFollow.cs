using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    [Header("Enable this script and unparent the camera from the mech if you want the camera to not rotate with the mech")]
    public Transform mechtransform;
    [SerializeField] private float cameraoffset;
    private Vector3 targetposition;
    [SerializeField] private bool lockCamera;

    void Update()
    {
        if (mechtransform.position != targetposition)
        {
            targetposition = mechtransform.position;
            targetposition.y = cameraoffset;


            transform.position = targetposition;
        }
    }
}
