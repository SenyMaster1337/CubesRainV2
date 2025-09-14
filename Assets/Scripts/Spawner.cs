using UnityEngine;
using UnityEngine.Pool;

namespace Spawners
{
    public abstract class Spawner<T> : MonoBehaviour where T : MonoBehaviour
    {
        [SerializeField] protected T _prefab;
        [SerializeField] protected ColorChanger _colorChanger;
        [SerializeField] protected ObjectSpawnCountText _spawnCountText;
        [SerializeField] protected ObjectCreatedCountText _createdCountText;
        [SerializeField] protected ObjectActiveCountText _activeCountText;
        [SerializeField] private int _poolCapacity;
        [SerializeField] private int _poolMaxSize;

        private ObjectPool<T> _objectPool;
        private int _spawnedObjectCount = 0;
        private int _activeObjectCount = 0;

        protected int _createdObjectCount = 0;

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

        private void Start()
        {
            _spawnCountText.ChangeText(_spawnedObjectCount);
            _createdCountText.ChangeText(_createdObjectCount);
            _activeCountText.ChangeText(_activeObjectCount);
        }

        public virtual T CreateFunc() { return null; }

        public virtual void DestroyObject(T @object)
        {
            Destroy(@object.gameObject);
        }

        public virtual void ReleaseObjectToPool(T @object)
        {
            _objectPool.Release(@object);
            _activeCountText.ChangeText(_activeObjectCount--);
        }

        public virtual void ChangeParameters(T @object)
        {
            @object.gameObject.SetActive(true);
            _activeCountText.ChangeText(_activeObjectCount++);
        }

        public void SpawnObject()
        {
            _objectPool.Get();
            _spawnCountText.ChangeText(_spawnedObjectCount++);
        }
    }
}
