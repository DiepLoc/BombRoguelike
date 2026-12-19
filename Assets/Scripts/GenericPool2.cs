using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts
{
    internal class GenericPool2
    {
        private ObjectPool<GameObject> pool;

        public GenericPool2(GameObject prefab, Transform parent, int baseSize, int maxSize)
        {
            pool = new ObjectPool<GameObject>(
                () =>
                {
                    var obj = UnityEngine.Object.Instantiate(prefab, parent);
                    return obj;
                },
                (obj) =>
                {
                    obj.SetActive(true);
                },
                (obj) =>
                {
                    obj.SetActive(false);
                },
                (obj) =>
                {
                    if (obj != null)
                        UnityEngine.Object.Destroy(obj);
                }, collectionCheck: true, defaultCapacity: baseSize, maxSize: maxSize
                );
        }

        public GameObject Get()
        {
            return pool.Get();
        }

        public void Release(GameObject obj)
        {
            pool.Release(obj);
        }
    }
}
