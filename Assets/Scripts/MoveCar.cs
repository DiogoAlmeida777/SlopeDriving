using UnityEngine;

public class MoveCar : MonoBehaviour
{
    public float moveSpeed;
    public float fuel;
    [SerializeField] private Driver driver;

    // Update is called once per frame
    void Update()
    {
        if (fuel <= 0f) return;

        Vector3 dPosition = driver.move(moveSpeed) * Time.deltaTime;
        transform.Translate(dPosition,Space.Self);
        fuel -= dPosition.magnitude;
    }
}
