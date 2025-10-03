using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour {

    public Transform carTransform;
    [Range(1, 20)]
    public float followSpeed = 2f;
    [Range(1, 20)]
    public float lookSpeed = 5f;

    // How far ahead of the car the camera will look (so it looks in the car's forward direction)
    public float lookAheadDistance = 6f;
    // vertical offset added to the look target (so camera doesn't aim at the wheels)
    public float lookHeightOffset = 1.2f;

    // camera offset expressed in the car's local space (calculated at Start)
    Vector3 localCameraOffset;

    void Start(){
        if (carTransform == null){
            Debug.LogError("CameraFollow: carTransform not assigned.");
            enabled = false;
            return;
        }

        // store the camera position relative to the car in LOCAL space
        localCameraOffset = carTransform.InverseTransformPoint(transform.position);
    }

    // use LateUpdate for camera movement (after physics & character movement)
    void FixedUpdate()
    {
        // compute the world position that corresponds to the camera's initial local offset
        Vector3 targetPos = carTransform.TransformPoint(localCameraOffset);

        // smooth position
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // look at a point slightly ahead of the car (so camera faces same direction as car)
        Vector3 lookTarget = carTransform.position + carTransform.forward * lookAheadDistance + Vector3.up * lookHeightOffset;
        Quaternion targetRot = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);

        // smooth rotation
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, lookSpeed * Time.deltaTime);
    }
}
