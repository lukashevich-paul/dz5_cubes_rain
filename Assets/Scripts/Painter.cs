using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Painter : MonoBehaviour
{
    [SerializeField] private Color _defaultColor = Color.white;
    [SerializeField] private float _delay = 0.5f;
    [SerializeField] private float _decreaseAlphaTime = 2f;
    [SerializeField] private float _minAlpha = 0.2f;
    private Renderer _objectRenderer;
    private WaitForSeconds _wait;
    private Coroutine _coroutine;

    private void Awake()
    {
        _objectRenderer = GetComponent<Renderer>();
        _wait = new WaitForSeconds(_delay);
        ResetColor();
    }

    public void SetRandomColor()
    {
        _objectRenderer.material.color = Random.ColorHSV();
    }

    public void ResetColor()
    {
        _objectRenderer.material.color = _defaultColor;
    }

    public void BecomeTransparent()
    {
        if (_coroutine == null)
            _coroutine = StartCoroutine(DecreaseAlpha());
    }

    private IEnumerator DecreaseAlpha()
    {
        Color color = _objectRenderer.material.color;

        while (color.a > _minAlpha)
        {
            color.a = Mathf.MoveTowards(color.a, _minAlpha, _delay / _decreaseAlphaTime);
            _objectRenderer.material.color = color;

            yield return _wait;

        }

        StopCoroutine(_coroutine);
        _coroutine = null;
    }
}
