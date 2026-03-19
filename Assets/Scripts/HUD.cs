using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public TextMeshProUGUI hitsLabel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void OnHitsIncrement(int hits)
    {
        hitsLabel.SetText($"Hits: {hits}");
    }
    
}
