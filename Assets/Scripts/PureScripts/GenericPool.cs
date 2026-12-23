using UnityEngine;
using UnityEngine.Pool;

public class GenericPool<T> where T : Component
{
    private ObjectPool<T> pool;

    public GenericPool(T prefab, Transform parent, int baseSize, int maxSize)
    {
        pool = new ObjectPool<T>(
            () =>
            {
                T obj = UnityEngine.Object.Instantiate(prefab, parent);
                return obj;
            },
            (obj) =>
            {
                obj.gameObject.SetActive(true);
            },
            (obj) =>
            {
                obj.gameObject.SetActive(false);
            },
            (obj) =>
            {
                //if (obj != null)
                UnityEngine.Object.Destroy(obj.gameObject);
            }, collectionCheck: true, defaultCapacity: baseSize, maxSize: maxSize
            );
    }

    public T Get()
    {
        return pool.Get();
    }

    public void Release(T obj)
    {
        pool.Release(obj);
    }
}
