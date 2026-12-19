
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    private GameObject targetObject;
    private Transform target;
    

    [Header("Camera Settings")]
    [SerializeField] private float distance = 7f;
    [SerializeField] private float height = 4f;
    [SerializeField] private float lookHeight = 1.2f;

    [Header("Smoothing")]
    [SerializeField] private float positionSmoothTime = 0.2f;
    [SerializeField] private float rotationSmoothSpeed = 5f;

    private Vector3 positionVelocity;


    private void LateUpdate()
    {
        targetObject = GameObject.FindGameObjectWithTag("Player");
        target = targetObject.transform;
        
        if (target == null)
            return;

        // Calculate desired camera position
        Vector3 desiredPosition =
            target.position -
            target.forward * distance +
            Vector3.up * height;

        // Smooth camera movement
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref positionVelocity,
            positionSmoothTime
        );

        // Calculate look direction
        Vector3 lookTarget =
            target.position + Vector3.up * lookHeight;

        Vector3 direction = lookTarget - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation =
                Quaternion.LookRotation(direction);

            // Smooth camera rotation
            float smoothFactor =
                1f - Mathf.Exp(-rotationSmoothSpeed * Time.deltaTime);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                smoothFactor
            );
        }
    }
}
