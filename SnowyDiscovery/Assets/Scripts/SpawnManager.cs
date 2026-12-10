using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] Icebergs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnIceberg()
    {
               int index = Random.Range(0, Icebergs.Length);
        Instantiate(Icebergs[index], new Vector3(Random.Range(-10f, 10f), 0, 20), Quaternion.identity);
    }
}
