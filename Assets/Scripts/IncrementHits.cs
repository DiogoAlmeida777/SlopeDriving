using UnityEngine;

public class IncrementHits : MonoBehaviour
{
    public PlayerStats p1Stats;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball") || collision.gameObject.CompareTag("Car"))
        {
            p1Stats.hits++;
        }
    }
}
