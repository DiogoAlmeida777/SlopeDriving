using UnityEngine;

public class ShowHitCount : MonoBehaviour
{
    public PlayerStats p1Stats;
    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 100, 20), $"Hits: {p1Stats.hits}");
    }
}
