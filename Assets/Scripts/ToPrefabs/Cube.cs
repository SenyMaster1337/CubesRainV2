using System.Collections;
using UnityEngine;

public class Cube : GamePrefabs.GamePrefab<Cube>
{
    [SerializeField] private int _minLifetime = 2;
    [SerializeField] private int _maxLifetime = 6;

    private ColorChanger _colorChanger;
    private Coroutine _lifetimeCoroutine;
    private bool _haveTouched = false;

    public void Init(ColorChanger colorChanger)
    {
        _colorChanger = colorChanger;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_haveTouched == false)
        {
            if (collision.collider.TryGetComponent(out Platform platform))
            {
                _haveTouched = true;
                _colorChanger.SetColor(Renderer);
                StartLifetimeCount();
            }
        }
    }

    private void StartLifetimeCount()
    {
        if (_lifetimeCoroutine != null)
            StopCoroutine(_lifetimeCoroutine);

        _lifetimeCoroutine = StartCoroutine(CountLifetime());
    }

    private IEnumerator CountLifetime()
    {
        float delay = UnityEngine.Random.Range(_minLifetime, _maxLifetime);

        yield return new WaitForSeconds(delay);

        ResetParameters();
        InvokeResetParameters(this);
    }

    public override void ResetParameters()
    {
        _colorChanger.SetDefaultColor(Renderer);
        base.ResetParameters();
        _haveTouched = false;
    }
}
