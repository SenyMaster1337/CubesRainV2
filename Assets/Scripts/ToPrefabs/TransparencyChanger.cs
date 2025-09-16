using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransparencyChanger : MonoBehaviour
{
    [SerializeField] private float _changeAlphaValue = 0.1f;
    [SerializeField] private float _delayChangeValue = 0.1f;

    private Coroutine _coroutine;
    private List<Renderer> _renderers = new List<Renderer>();
    private Color _originalApha;
    private float _targetAlphaValue = 0;
    private float _limitAlphaValue = 0.1f;

    public void SetOriginalAplha(Color color)
    {
        color = _originalApha;
    }

    public void RegisterRenderer(Renderer renderer)
    {
        if (_renderers.Contains(renderer) == false)
        {
            _renderers.Add(renderer);
        }

        StartChangeAlphaForAllRenderers();
    }

    private void StartChangeAlphaForAllRenderers()
    {
        foreach (var renderer in _renderers)
        {
            if (renderer != null)
            {
                StartChangeAlpha(renderer);
            }
        }
    }

    private void StartChangeAlpha(Renderer renderer)
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(ChangeAlpha(renderer));
    }

    private IEnumerator ChangeAlpha(Renderer renderer)
    {
        var wait = new WaitForSeconds(_delayChangeValue);

        if (renderer != null)
        {
            Color startColor = renderer.material.color;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, _targetAlphaValue);
            _originalApha = startColor;

            while (renderer.material.color.a >= _limitAlphaValue)
            {
                renderer.material.color = Color.Lerp(renderer.material.color, endColor, _changeAlphaValue);
                yield return wait;
            }
        }
    }
}
