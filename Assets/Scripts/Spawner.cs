using System;
using UnityEngine;
using UnityEngine.Pool;

namespace Spawners
{
    public abstract class Spawner<T> : MonoBehaviour where T : MonoBehaviour
    {
        [SerializeField] protected T Prefab;
        [SerializeField] private int _poolCapacity;
        [SerializeField] private int _poolMaxSize;

        private ObjectPool<T> _objectPool;
        private int _spawnedObjectCount = 0;
        private int _activeObjectCount = 0;
        private IObserverPublisher<int> _spawnCountObserver;
        private IObserverPublisher<int> _createdCountObserver;
        private IObserverPublisher<int> _activeCountObserver;

        protected int CreatedObjectCount = 0;

        private void Awake()
        {
            _objectPool = new ObjectPool<T>
                (
                createFunc: () => CreateFunc(),
                actionOnGet: (@object) => ChangeParameters(@object),
                actionOnRelease: (@object) => @object.gameObject.SetActive(false),
                actionOnDestroy: (@object) => DestroyObject(@object),
                collectionCheck: true,
                defaultCapacity: _poolCapacity,
                maxSize: _poolMaxSize
                );
        }

        public void InitSpawn(IObserverPublisher<int> spawnCountObserver) => _spawnCountObserver = spawnCountObserver;

        public void InitCreate(IObserverPublisher<int> createdCountObserver) => _createdCountObserver = createdCountObserver;

        public void InitActive(IObserverPublisher<int> activeCountObserver) => _activeCountObserver = activeCountObserver;

        public abstract T CreateFunc();

        public virtual void DestroyObject(T @object)
        {
            Destroy(@object.gameObject);
        }

        public virtual void ReleaseObjectToPool(T @object)
        {
            _objectPool.Release(@object);
            _activeCountObserver.Publish(_activeObjectCount--);
        }

        public virtual void ChangeParameters(T @object)
        {
            @object.gameObject.SetActive(true);
            _activeCountObserver.Publish(_activeObjectCount++);
        }

        public void SpawnObject()
        {
            _objectPool.Get();
            _spawnCountObserver.Publish(_spawnedObjectCount++);
        }

        protected void InvokeChangeCreateSpawnValue(int value)
        {
            _createdCountObserver.Publish(value);
        }
    }
}
