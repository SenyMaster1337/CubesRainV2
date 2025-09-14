using UnityEngine;

public class SphereInfoShower : InfoShower
{
    [SerializeField] private SphereSpawner _sphereSpawner;

    private void OnEnable()
    {
        _sphereSpawner.OnSpawnCountChanged += SpawnCountText.ChangeText;
        _sphereSpawner.OnCreateCountChanged += CreatedCountText.ChangeText;
        _sphereSpawner.OnActiveCountChanged += ActiveCountText.ChangeText;
    }

    private void OnDisable()
    {
        _sphereSpawner.OnSpawnCountChanged -= SpawnCountText.ChangeText;
        _sphereSpawner.OnCreateCountChanged -= CreatedCountText.ChangeText;
        _sphereSpawner.OnActiveCountChanged -= ActiveCountText.ChangeText;
    }
}
