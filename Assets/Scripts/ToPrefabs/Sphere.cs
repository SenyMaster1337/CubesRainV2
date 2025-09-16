using System.Collections;
using UnityEngine;

public class Sphere : GamePrefabs.GamePrefab<Sphere>
{
    [SerializeField] private int _minLifetime = 2;
    [SerializeField] private int _maxLifetime = 5;

    private ColorChanger _colorChanger;
    private TransparencyChanger _transparencyChanger;
    private Exploder _exploder;
    private Coroutine _coroutine;

    public void Init(ColorChanger colorChanger, Exploder exploder, TransparencyChanger transparencyChanger)
    {
        _colorChanger = colorChanger;
        _exploder = exploder;
        _transparencyChanger = transparencyChanger;
    }

    public void StartLifetimeCount()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(CountLifetime());
    }

    private IEnumerator CountLifetime()
    {
        float delay = UnityEngine.Random.Range(_minLifetime, _maxLifetime);

        _colorChanger.SetColor(Renderer);
        _transparencyChanger.RegisterRenderer(Renderer);

        yield return new WaitForSeconds(delay);

        _exploder.Explode(this.transform.position);
        ResetParameters();
        InvokeResetParameters(this);
    }

    public override void ResetParameters()
    {
        _transparencyChanger.SetOriginalAplha(Renderer.material.color);
        _colorChanger.SetDefaultColor(Renderer);
        base.ResetParameters();
    }
}
