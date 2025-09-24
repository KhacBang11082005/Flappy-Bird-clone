using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public GameObject pipePrefab;
    public int poolSize = 5;

    private List<GameObject> pool = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject pipe = Instantiate(pipePrefab, Vector3.zero, Quaternion.identity);
            pipe.SetActive(false);
            pool.Add(pipe);
        }
    }

    public GameObject GetPooledPipe()
    {
        foreach (GameObject pipe in pool)
        {
            if (!pipe.activeInHierarchy)
            {
                return pipe;
            }
        }

        // Nếu hết pipe, tạo mới và thêm vào pool (vô hạn)
        GameObject newPipe = Instantiate(pipePrefab);
        pool.Add(newPipe);
        return newPipe;
    }
}
