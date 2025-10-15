using UnityEngine;

public class SecondOrderDynamics {
    
    private Vector3? targetPosition;
    private Vector3? currentPosition, currentVelocity;
    private float k1, k2, k3; //Constants for current velocity, current acceleration, and target velocity

    public SecondOrderDynamics(float f, float z, float r, Vector3 startPos) {
        //Calculate constants
        k1 = z / (Mathf.PI * f);
        k2 = 1 / ((2 * Mathf.PI * f) * (2 * Mathf.PI * f));
        k3 = r * z / (2 * Mathf.PI * f);

        targetPosition = startPos;
        currentPosition = startPos;
        currentVelocity = Vector3.zero;
    }

    // Update is called once per frame
    public Vector3? UpdateMovement(float deltatime, Vector3 targetPos, Vector3? targetVelocity = null) {
        //Estimate targetVelocity if it does not exist
        if (targetVelocity == null) {
            targetVelocity = (targetPos - targetPosition) / deltatime;
            targetPosition = targetPos;
        }
        //Calculate position based on velocity, and velocity based on acceleration
        currentPosition = currentPosition + currentVelocity * deltatime;
        currentVelocity = currentVelocity + (targetPos + k3 * targetVelocity - currentPosition - k1 * currentVelocity) * deltatime / k2;
        return currentPosition;
    }
}
