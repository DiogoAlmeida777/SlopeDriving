using UnityEngine;
using UnityEngine.InputSystem;

public class Human : Driver
{
    private Vector3 dPosition = Vector3.zero;

    void OnMove(InputValue value)
    {
        dPosition = value.Get<Vector3>();
    }


    public override Vector3 move(float speed)
    {
        return dPosition * speed;
    }

}
