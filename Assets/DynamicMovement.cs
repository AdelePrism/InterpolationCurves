using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicMovement : MonoBehaviour
{
    [SerializeField][Range(0f, 10f)] private float frequency;
    [SerializeField][Range(0f, 2f)] private float zeta;
    [SerializeField][Range(-10f, 10f)] private float response;
    [SerializeField] private Transform target;

    private float f0, z0, r0; //Variables to track if the serializable values change, so that the setup can be done

    private SecondOrderDynamics func;

    private void Awake() => InitFunction();

    private void Update() {
        //Dont do anything if there is no target
        if (target == null) {
            return;
        }
        //Debug.Log("Hi");
        //If values have changed, do setup
        if (frequency != f0 || zeta != z0 || response != r0) {
            InitFunction();
            Debug.Log("Redid Setup");
        } else { //Do calculation of position, velocity, etc
            Vector3? output = func.UpdateMovement(Time.deltaTime, target.position);

            if (output != null) {
                Debug.Log("Should update");
                transform.position = new Vector3(output.Value.x, output.Value.y, output.Value.z);
            }
        }
    }

    private void InitFunction() {
        //Set the checking variables to their corresponding variables again
        f0 = frequency;
        z0 = zeta;
        r0 = response;

        //Restart the script
        func = new SecondOrderDynamics(frequency, zeta, response, transform.position);
    }
}
