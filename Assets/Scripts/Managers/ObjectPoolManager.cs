using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ObjectPoolManager : MonoBehaviour
{
    private static readonly Dictionary<string, PooledObjectInfo> ObjectPools = new();

    public static T SpawnObject<T>(
        T prefab,
        Vector3 position,
        Quaternion rotation)
        where T : MonoBehaviour, IPoolable
    {
        if (prefab == null)
        {
            Debug.LogError("SpawnObject called with null prefab!");
            return null;
        }

        string key = prefab.name;

        if (!ObjectPools.TryGetValue(key, out var pool))
        {
            pool = new PooledObjectInfo();
            ObjectPools[key] = pool;
        }

        GameObject obj = pool.GetInactiveObject(prefab.gameObject, position, rotation);

        T component = obj.GetComponent<T>();

        // IMPORTANT: reset BEFORE gameplay systems use this object
        component.ReInitialize();

        return component;
    }

    public static void ReturnObjectToPool<T>(T obj)
        where T : MonoBehaviour, IPoolable
    {
        if (obj == null)
        {
            Debug.LogError("ReturnObjectToPool called with null object!");
            return;
        }

        string key = obj.name.Replace("(Clone)", "").Trim();

        if (!ObjectPools.TryGetValue(key, out var pool))
        {
            Debug.LogError($"No pool found for object: {key}");
            return;
        }

        obj.gameObject.SetActive(false);
        pool.InactiveObjects.Add(obj.gameObject);
    }
}

public class PooledObjectInfo
{
    public readonly List<GameObject> InactiveObjects = new();

    public GameObject GetInactiveObject(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation)
    {
        GameObject obj = InactiveObjects.FirstOrDefault();

        if (obj == null)
        {
            obj = Object.Instantiate(prefab, position, rotation);
        }
        else
        {
            InactiveObjects.Remove(obj);
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }

        return obj;
    }
}