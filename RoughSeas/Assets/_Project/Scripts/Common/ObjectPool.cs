using System.Collections.Generic;
using UnityEngine;

namespace RoughSeas.Common
{
    /// <summary>
    /// Stores the objects that are no longer needed and hands them out again, instead of destroying them and creating new ones.
    /// </summary>
    public class ObjectPool<T> where T : Component, IPoolable
    {
        private readonly T prefab;
        private readonly List<T> freeItems = new List<T>();

        public ObjectPool(T prefab)
        {
            this.prefab = prefab;
        }

        /// <summary>
        /// Returns a stored object, or a new one if there is none. It comes deactivated, so it can be prepared before it appears.
        /// </summary>
        public T Get()
        {
            T item;

            if (freeItems.Count > 0)
            {
                item = freeItems[freeItems.Count - 1];
                freeItems.RemoveAt(freeItems.Count - 1);
            }
            else
            {
                item = Object.Instantiate(prefab);
                item.gameObject.SetActive(false);
            }

            item.OnTakenFromPool();
            return item;
        }

        /// <summary>
        /// Deactivates an object and stores it for the next time.
        /// </summary>
        public void Release(T item)
        {
            item.OnReturnedToPool();
            item.gameObject.SetActive(false);
            freeItems.Add(item);
        }
    }
}
