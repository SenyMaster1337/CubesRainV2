using System;
using System.Collections;
using UnityEngine;

public class CubesSpawner : Spawners.Spawner<Cube>
{
    [SerializeField] private float _delay;

    private int _minRandomPositionX = -10;
    private int _maxRandomPositionX = 10;
    private int _minRandomPositionZ = -10;
    private int _maxRandomPositionZ = 10;
    private int _positionY = 10;
    private Vector3 _cubePosition;
    private Coroutine _lifetimeCoroutine;
    private bool _isSpawnerEnabled = true;

    public event Action<Vector3> CubeReturntedToPool;

    private void Start()
    {
        StartCubesSpawnCount();
    }

    public override Cube CreateFunc()
    {
        Cube cube = Instantiate(_prefab);
        _createdCountText.ChangeText(_createdObjectCount++);

        cube.Init(_colorChanger);
        cube.ParametersReseted += ReleaseObjectToPool;

        return cube;
    }

    public override void DestroyObject(Cube cube)
    {
        cube.ParametersReseted -= ReleaseObjectToPool;
        base.DestroyObject(cube);
    }

    public override void ReleaseObjectToPool(Cube cube)
    {
        _cubePosition = cube.transform.position;
        base.ReleaseObjectToPool(cube);
        CubeReturntedToPool?.Invoke(_cubePosition);
    }

    public override void ChangeParameters(Cube cube)
    {
        int randomPositionX = UnityEngine.Random.Range(_minRandomPositionX, _maxRandomPositionX);
        int randomPositionZ = UnityEngine.Random.Range(_minRandomPositionZ, _maxRandomPositionZ);

        cube.transform.position = new Vector3(randomPositionX, _positionY, randomPositionZ);
        base.ChangeParameters(cube);
    }

    private void StartCubesSpawnCount()
    {
        if (_lifetimeCoroutine != null)
            StopCoroutine(_lifetimeCoroutine);

        _lifetimeCoroutine = StartCoroutine(CountCubesSpawn());
    }

    private IEnumerator CountCubesSpawn()
    {
        var wait = new WaitForSeconds(_delay);

        while (_isSpawnerEnabled)
        {
            yield return wait;
            SpawnObject();
        }
    }
}
