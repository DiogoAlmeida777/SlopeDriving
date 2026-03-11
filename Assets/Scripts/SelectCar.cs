using UnityEngine;

public class SelectCar : MonoBehaviour
{
    public GameObject[] carPrefabs;
    private int currCarIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currCarIndex = Random.Range(0, carPrefabs.Length);
        for (int i = 0; i < carPrefabs.Length; i++)
        {
            carPrefabs[i].SetActive(i == currCarIndex);
        }
    }
}
