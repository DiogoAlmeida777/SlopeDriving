using UnityEngine;

public class Destroy : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < -100)
        {
            Destroy(gameObject);
        }
    }
}
