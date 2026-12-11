using UnityEngine;
using System.Collections.Generic;

// Object pool for the small "puff" effects.
// Instead of Instantiate and Destroy every time, we reuse the same objects.
// usePool = false is the "before" version for the Profiler, usePool = true is the "after".
public class EffectPool : MonoBehaviour
{
    public static EffectPool Instance;

    public GameObject prefab;
    public int startCount = 20;
    public bool usePool = true;

    Stack<GameObject> free = new Stack<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (!usePool) return;

        // make some objects at the start so we do not create them during the game
        for (int i = 0; i < startCount; i++)
        {
            GameObject go = Instantiate(prefab, transform);
            go.SetActive(false);
            free.Push(go);
        }
    }

    void Update()
    {
        // test for the Profiler: F2 makes 300 puffs at once
        if (Input.GetKeyDown(KeyCode.F2))
        {
            for (int i = 0; i < 300; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-8f, 8f), Random.Range(-5f, 5f), 0);
                Get(pos);
            }
        }
    }

    public GameObject Get(Vector3 position)
    {
        GameObject go;
        if (usePool && free.Count > 0)
        {
            go = free.Pop();
        }
        else
        {
            go = Instantiate(prefab, transform);
        }
        go.transform.position = position;
        go.SetActive(true);
        return go;
    }

    public void Release(GameObject go)
    {
        if (usePool)
        {
            go.SetActive(false);
            free.Push(go);
        }
        else
        {
            Destroy(go);
        }
    }

    // short helper, does nothing if the scene has no pool
    public static void SpawnPuff(Vector3 position)
    {
        if (Instance != null) Instance.Get(position);
    }
}
