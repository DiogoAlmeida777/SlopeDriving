using System.Collections;
using UnityEngine;

public class BallSpawner : Spawner
{
    public GameObject ballPrefab;
    public int xmin = -7;
    public int xmax = 7;
    public int ymin = 40;
    public int ymax = 50;
    public int zmin = 0;
    public int zmax = 95;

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
            float x = Random.Range(xmin, xmax);
            float y = Random.Range(ymin, ymax);
            float z = Random.Range(zmin, zmax);
            Vector3 pos = new Vector3(x, y, z);
            Instantiate(ballPrefab, pos, Quaternion.identity);
            yield return delay;
        }
    }
}
