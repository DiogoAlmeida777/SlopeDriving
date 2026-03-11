using System.Collections;
using UnityEngine;

public class CarSpawner : Spawner
{
    public GameObject carPrefab;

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
            Instantiate(carPrefab,transform.position, transform.localRotation);
            yield return delay;
        }
    }
}
