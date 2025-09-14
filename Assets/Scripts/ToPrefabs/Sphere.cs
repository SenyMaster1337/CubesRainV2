using System;
using System.Collections;
using UnityEngine;

public class Sphere : MonoBehaviour
{
    [SerializeField] private int _minLifetime = 2;
    [SerializeField] private int _maxLifetime = 5;

    private ColorChanger _colorChanger;
    private Exploder _exploder;
    private Renderer _renderer;
    private Rigidbody _rigidbody;
    private Coroutine _coroutine;

    public event Action<Sphere> ParametersReseted;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Init(ColorChanger colorChanger, Exploder exploder)
    {
        _colorChanger = colorChanger;
        _exploder = exploder;
    }

    public void StartLifetimeCount()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(CountLifetime());
    }

    private IEnumerator CountLifetime()
    {
        _colorChanger.SetBlackMaterial(_renderer);
        StartMakeTransparent();

        float delay = UnityEngine.Random.Range(_minLifetime, _maxLifetime);

        yield return new WaitForSeconds(delay);

        _exploder.Explode(this.transform.position);
        ResetParameters();
        ParametersReseted?.Invoke(this);
    }

    private void ResetParameters()
    {
        _colorChanger.SetDefaultMaterial(_renderer);
        this.transform.rotation = Quaternion.identity;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    public void StartMakeTransparent()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(MakeTransparent());
    }

    private IEnumerator MakeTransparent()
    {
        var wait = new WaitForSeconds(0.1f);

        Color endColor = new Color(_renderer.material.color.r, _renderer.material.color.g, _renderer.material.color.b, 0);

        while (_renderer.material.color.a >= 0)
        {
            _renderer.material.color = Color.Lerp(_renderer.material.color, endColor, 0.05f);
            yield return wait;
        }
    }
}
