using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public UnityEvent<int> playerHit;
    private int hits;

    private void Awake()
    {
        hits = 0;
    }

    public void OnPlayerHit()
    {
        hits++;
        playerHit?.Invoke(hits);
    }

}
