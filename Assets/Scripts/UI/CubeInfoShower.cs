using UnityEngine;

public class CubeInfoShower : InfoShower
{
    [SerializeField] private CubesSpawner _cubesSpawner;

    private void OnEnable()
    {
        _cubesSpawner.OnSpawnCountChanged += SpawnCountText.ChangeText;
        _cubesSpawner.OnCreateCountChanged += CreatedCountText.ChangeText;
        _cubesSpawner.OnActiveCountChanged += ActiveCountText.ChangeText;
    }

    private void OnDisable()
    {
        _cubesSpawner.OnSpawnCountChanged -= SpawnCountText.ChangeText;
        _cubesSpawner.OnCreateCountChanged -= CreatedCountText.ChangeText;
        _cubesSpawner.OnActiveCountChanged -= ActiveCountText.ChangeText;
    }
}
