using UnityEngine;

public class InfoShower<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] protected T _spawner;
    [SerializeField] protected ObjectSpawnCountText SpawnCountText;
    [SerializeField] protected ObjectCreatedCountText CreatedCountText;
    [SerializeField] protected ObjectActiveCountText ActiveCountText;

    private EventObserver<int> _spawnCountObserver;
    private EventObserver<int> _createdCountObserver;
    private EventObserver<int> _activeCountObserver;

    private void Awake()
    {
        _spawnCountObserver = new EventObserver<int>();
        _createdCountObserver = new EventObserver<int>();
        _activeCountObserver = new EventObserver<int>();

        SpawnCountText.Init(_spawnCountObserver);
        CreatedCountText.Init(_createdCountObserver);
        ActiveCountText.Init(_activeCountObserver);

        if (_spawner.TryGetComponent(out CubesSpawner cubesSpawner))
        {
            cubesSpawner.InitSpawn(_spawnCountObserver);
            cubesSpawner.InitCreate(_createdCountObserver);
            cubesSpawner.InitActive(_activeCountObserver);
        }
        if (_spawner.TryGetComponent(out SphereSpawner sphereSpawner))
        {
            sphereSpawner.InitSpawn(_spawnCountObserver);
            sphereSpawner.InitCreate(_createdCountObserver);
            sphereSpawner.InitActive(_activeCountObserver);
        }
    }
}
