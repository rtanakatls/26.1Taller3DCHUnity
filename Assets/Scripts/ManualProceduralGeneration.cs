using System.Collections.Generic;
using UnityEngine;

public class ManualProceduralGeneration : MonoBehaviour
{
    [SerializeField] private List<GameObject> prefabs;
    [SerializeField] private Transform tracker;
    private int currentIndex;


    private void Generate()
    {
        GameObject obj = Instantiate(prefabs[currentIndex % prefabs.Count]);
        obj.transform.position = transform.position + transform.forward * 10;
        transform.position += transform.forward * 10;
        currentIndex++;
    }

    private void Update()
    {
        if (tracker.transform.position.z + 100 >= transform.position.z)
        {
            Generate();
        }
    }

}
