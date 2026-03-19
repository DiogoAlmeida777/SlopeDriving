using System.Collections;
using UnityEngine;

public class CarSpawner : Spawner
{
    public GameObject[] carPrefabs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(spawn());
    }

    public override IEnumerator spawn()
    {
        yield return new WaitForSeconds(initialDelay);
        WaitForSeconds delay = new WaitForSeconds(inBetweenDelay);
        while (true)
        {
            int i = Random.Range(0, carPrefabs.Length);
            Instantiate(carPrefabs[i],transform.position, transform.localRotation);
            yield return delay;
        }
    }
}
