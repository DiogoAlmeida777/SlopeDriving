using System.Collections;
using UnityEngine;

abstract public class Spawner : MonoBehaviour
{
    public float initialDelay = 1f;
    public float inBetweenDelay = 5f;
    abstract public IEnumerator spawn();
}
