using UnityEngine;

public class SphereSpawner : Spawners.Spawner<Sphere>
{
    [SerializeField] private CubesSpawner _cubesSpawner;
    [SerializeField] private ColorChanger _colorChanger;
    [SerializeField] private Exploder _exploder;
    [SerializeField] private TransparencyChanger _transparencyChanger;

    private Vector3 _spawnPosition;

    private void OnEnable()
    {
        _cubesSpawner.CubeReturnedToPool += SpawnSphere;
    }

    private void OnDisable()
    {
        _cubesSpawner.CubeReturnedToPool -= SpawnSphere;
    }

    public override Sphere CreateFunc()
    {
        Sphere sphere = Instantiate(Prefab);
        InvokeChangeCreateSpawnValue(CreatedObjectCount++);

        sphere.Init(_colorChanger, _exploder, _transparencyChanger);
        sphere.ParametersReseted += ReleaseObjectToPool;

        return sphere;
    }

    public override void DestroyObject(Sphere sphere)
    {
        sphere.ParametersReseted -= ReleaseObjectToPool;
        base.DestroyObject(sphere);
    }

    public override void ChangeParameters(Sphere sphere)
    {
        sphere.transform.position = _spawnPosition;
        base.ChangeParameters(sphere);
        sphere.StartLifetimeCount();
    }

    public void SpawnSphere(Vector3 spawnPosition)
    {
        _spawnPosition = spawnPosition;
        SpawnObject();
    }
}
