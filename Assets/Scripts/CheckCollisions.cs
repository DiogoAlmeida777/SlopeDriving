using UnityEngine;
using UnityEngine.Events;

public class CheckCollisions : MonoBehaviour
{
    public UnityEvent collisionEvent;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball") || collision.gameObject.CompareTag("Car"))
        {
            collisionEvent?.Invoke();
        }   
    }

    private void OnEnable()
    {
        collisionEvent.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>().OnPlayerHit);
    }

    private void OnDisable()
    {
        if (collisionEvent != null)
            collisionEvent.RemoveListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>().OnPlayerHit);
    }
}
