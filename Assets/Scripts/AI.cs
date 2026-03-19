using UnityEngine;

public class AI : Driver
{
    private Vector3 direction = Vector3.forward;
    private ProximitySensor sensor;

    void Awake()
    {
        sensor = GetComponent<ProximitySensor>();
        direction = Vector3.forward;
    }

    void OnEnable()
    {
            sensor.onTargetDetected += ChangeDirection;
    }

    void OnDisable()
    {
        sensor.onTargetDetected -= ChangeDirection;
    }

    public override Vector3 move(float speed)
    {
        return direction * speed;
    }

    void ChangeDirection(Vector3 newDirection)
    {
        // Conversao da direçao de world space para local space
        direction = transform.InverseTransformDirection(newDirection);
    }


}
