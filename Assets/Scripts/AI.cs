using UnityEngine;

public class AI : Driver
{
   public override Vector3 move(float speed)
    {
        return Vector3.forward * speed;
    }
}
