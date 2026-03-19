
// NAO ESTA A SER USADO

using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    public int hits;

    private void Reset()
    {
        hits = 0;
    }

}
