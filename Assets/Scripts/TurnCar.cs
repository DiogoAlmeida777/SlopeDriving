using UnityEngine;
using UnityEngine.InputSystem;

public class TurnCar : MonoBehaviour
{
    public float turnSpeed = 20.0f;
    private float turnDirection = 0;

    void OnRotate(InputValue value)
    {
        turnDirection = value.Get<float>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up,turnDirection*turnSpeed*Time.deltaTime);
    }
}
