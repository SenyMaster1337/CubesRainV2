using UnityEngine;


public class SphereSpawner : Spawners.Spawner<Sphere>
{
    [SerializeField] private CubesSpawner _cubesSpawner;
    [SerializeField] private Exploder _exploder;

    private Vector3 _cubePosition;

    private void OnEnable()
    {
        _cubesSpawner.CubeReturntedToPool += SpawnSphere;
    }

    private void OnDisable()
    {
        _cubesSpawner.CubeReturntedToPool -= SpawnSphere;
    }

    public override Sphere CreateFunc()
    {
        Sphere sphere = Instantiate(_prefab);
        _createdCountText.ChangeText(_createdObjectCount++);

        sphere.Init(_colorChanger, _exploder);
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
        sphere.transform.position = _cubePosition;
        base.ChangeParameters(sphere);
        sphere.StartLifetimeCount();
    }

    public void SpawnSphere(Vector3 cubePosition)
    {
        _cubePosition = cubePosition;
        SpawnObject();
    }
}
